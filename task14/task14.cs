using System;
using System.Threading;
using System.Globalization;

namespace task14;

public static class DefiniteIntegral
{
    private class CalculationState
    {
        public double TotalResult;
        public Exception? CaughtException; 
    }

    private class ThreadWorker
    {
        private readonly double start;
        private readonly double end;
        private readonly Func<double, double> function;
        private readonly double step;
        private readonly Barrier barrier;
        private readonly CalculationState state;

        public ThreadWorker(double start, double end, Func<double, double> function, double step, Barrier barrier, CalculationState state)
        {
            this.start = start;
            this.end = end;
            this.function = function;
            this.step = step;
            this.barrier = barrier;
            this.state = state;
        }
        public void Run()
        {
            try
            {
                int count_steps = (int)Math.Ceiling((end - start) / step);
                double actual_step = (end - start) / count_steps;
                double local_sum = (function(start) + function(end)) / 2.0;
                for (int i = 1; i < count_steps; i++)
                {
                    double x = start + i * actual_step;
                    local_sum += function(x);
                }
                local_sum *= actual_step;

                double current_total = state.TotalResult;
                while (true)
                {
                    double old_total = current_total;
                    double new_total = old_total + local_sum;
                    current_total = Interlocked.CompareExchange(ref state.TotalResult, new_total, old_total);
                    if (current_total == old_total) break;
                }
            }
            catch (Exception ex) { Interlocked.CompareExchange(ref state.CaughtException, ex, null); }
            finally { barrier.SignalAndWait(); }
        }
    }

    public static double Solve(double a, double b, Func<double, double>? function, double step, int threadsnumber)
    {
        if (function == null) throw new ArgumentNullException(nameof(function), "Функция не может быть null");
        if (threadsnumber <= 0) throw new ArgumentOutOfRangeException(nameof(threadsnumber), "Количество потоков должно быть больше нуля");
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step), "Размер шага разбиения должен быть строго больше нуля");
        if (a > b)
        {
            return -Solve(b, a, function, step, threadsnumber);
        }
        var state = new CalculationState();
        using var barrier = new Barrier(threadsnumber + 1);
        double interval = (b - a) / threadsnumber;
        for (int i = 0; i < threadsnumber; i++)
        {
            double start = a + i * interval;
            double end = start + interval;

            var worker = new ThreadWorker(start, end, function, step, barrier, state);
            var thread = new Thread(worker.Run);
            thread.Start();
        }
        barrier.SignalAndWait();

        if (state.CaughtException != null) throw new AggregateException("Произошла ошибка при вычислении интеграла в рабочем потоке", state.CaughtException);
        return state.TotalResult;
    }

    public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
    {
        if (function == null) throw new ArgumentNullException(nameof(function), "Функция не может быть null");
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step), "Размер шага разбиения должен быть строго больше нуля");
        if (a > b)
        {
            return -SolveSingleThread(b, a, function, step);
        }
        int count_steps = (int)Math.Ceiling((b - a) / step);
        double actual_step = (b - a) / count_steps;
        double sum = (function(a) + function(b)) / 2.0;
        for (int i = 1; i < count_steps; i++)
        {
            sum += function(a + i * actual_step);
        }
        return sum * actual_step;
    }
}
