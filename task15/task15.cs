using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using task14; 

double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
double target_accuracy = 1e-4;
double chosen_step = steps[0];
Console.WriteLine("[1/4] Анализ шагов на точность и эффективность многопоточноти:");
foreach (double step in steps)
{
    int repeat = 5;

    double single_ms = 0;
    for (int i = 0; i < repeat; i++)
    {
        Stopwatch sw = Stopwatch.StartNew();
        DefiniteIntegral.SolveSingleThread(-100, 100, Math.Sin, step);
        sw.Stop();
        single_ms += sw.Elapsed.TotalMilliseconds;
    }
    single_ms /= repeat;

    double multi_ms = 0;
    for (int i = 0; i < repeat; i++)
    {
        Stopwatch sw = Stopwatch.StartNew();
        DefiniteIntegral.Solve(-100, 100, Math.Sin, step, 4);
        sw.Stop();
        multi_ms += sw.Elapsed.TotalMilliseconds;
    }
    multi_ms /= repeat;

    double result = DefiniteIntegral.SolveSingleThread(-100, 100, Math.Sin, step);
    double eps = Math.Abs(result - 0.0);
    double step_efficiency = ((single_ms - multi_ms) / single_ms) * 100;
    Console.WriteLine($"    Шаг: {step:G1} | Погрешность: {eps:G2} | Однопоток: {single_ms:F4} мс | Многопоток(4): {multi_ms:F4} мс | Эффективность: {step_efficiency:F1}%");
    if (eps <= target_accuracy && step_efficiency >= 15.0)
    {
        chosen_step = step;
    }
}
Console.WriteLine($"ИТОГ [1/4]: Автоматически выбран шаг: {chosen_step:G1} - это минимальный размер шага, обеспечивающий оптимальную работу многопоточного алгоритма");

Console.WriteLine("\n[2/4] Тестирование выбранного шага на разном количестве потоков:");
int[] thread_сounts = { 1, 2, 4, 8, 12, 16 };
var multi_thread_results = new Dictionary<int, double>();
foreach (int thread in thread_сounts)
{
    double total_ms = 0;
    int repeat = 5;
    for (int i = 0; i < repeat; i++)
    {
        Stopwatch sw = Stopwatch.StartNew();
        DefiniteIntegral.Solve(-100, 100, Math.Sin, chosen_step, thread);
        sw.Stop();
        total_ms += sw.Elapsed.TotalMilliseconds;
    }
    double average_ms = total_ms / repeat;
    multi_thread_results[thread] = average_ms;
    Console.WriteLine($"    Потоков: {thread} | Среднее время: {average_ms:F2} мс");
}

Console.WriteLine("\n[3/4] Генерация графика производительности...");
double[] times_X = new double[thread_сounts.Length];
double[] threads_Y = new double[thread_сounts.Length];
for (int i = 0; i < thread_сounts.Length; i++)
{
    int thread = thread_сounts[i];
    threads_Y[i] = thread;
    times_X[i] = multi_thread_results[thread];
}
var plot = new ScottPlot.Plot();
var scatter = plot.Add.Scatter(times_X, threads_Y);
scatter.LineWidth = 3;
scatter.MarkerSize = 10;
plot.XLabel("Время вычисления функции Solve (мс)");
plot.YLabel("Количество потоков");
plot.Title($"Результаты исследования для шага {chosen_step:G1}");
plot.SavePng("research.png", 800, 500);
Console.WriteLine($"График сохранен в: task15/research.png");

Console.WriteLine("\n[4/4] Формирование финального отчета...");
double final_single_ms = 0;
for (int i = 0; i < 5; i++)
{
    Stopwatch sw = Stopwatch.StartNew();
    DefiniteIntegral.SolveSingleThread(-100, 100, Math.Sin, chosen_step);
    sw.Stop();
    final_single_ms += sw.Elapsed.TotalMilliseconds;
}
final_single_ms /= 5;

int optimal_multi_thread = 0;
double min_multi_time_ms = double.MaxValue;
foreach (var thread in multi_thread_results)
{
    if (thread.Value < min_multi_time_ms)
    {
        min_multi_time_ms = thread.Value;
        optimal_multi_thread = thread.Key;
    }
}
double percent = ((final_single_ms - min_multi_time_ms) / final_single_ms) * 100;

string report_path = "task15_report.txt";
using (StreamWriter writer = new StreamWriter(report_path))
{
    writer.WriteLine("                  Task №15                        ");
    writer.WriteLine("==================================================");
    writer.WriteLine($"1. Выбранный шаг интегрирования: {chosen_step:G1}");
    writer.WriteLine($"2. Оптимальное количество потоков: {optimal_multi_thread}");
    writer.WriteLine($"3. Время работы ОДНОПОТОЧНОЙ версии: {final_single_ms:F2} мс");
    writer.WriteLine($"4. Время работы лучшей МНОГОПОТОЧНОЙ версии: {min_multi_time_ms:F2} мс");
    writer.WriteLine($"5. Разница в скорости: {percent:F2}%");
    writer.WriteLine(percent >= 15.0 ? "ВЫВОД: Многопоточная реализация эффективнее однопоточной более чем на 15%" : "ВЫВОД: Разница менее 15%, требуется дополнительная оптимизация");
    writer.WriteLine("==================================================");
}
Console.WriteLine($"Отчет сохранен в: task15/{report_path}");
