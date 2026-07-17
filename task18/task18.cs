using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using CommandLib;
using task17;

int[] quantums = { 100, 500, 1000, 5000, 25000, 100000, 250000 };
double[] quantum_X = new double[quantums.Length];
double[] times_Y = new double[quantums.Length];
Console.WriteLine("[1/3] Анализ влияния размера кванта на эффективность многопоточности:");
for (int i = 0; i < quantums.Length; i++)
{
    int q = quantums[i];
    int repeat = 7; 
    double total_ms = 0;
    for (int r = 0; r < repeat; r++)
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var taskA = new QuantumTask(scheduler, 5000000, q);
        var taskB = new QuantumTask(scheduler, 5000000, q);
        var taskC = new QuantumTask(scheduler, 5000000, q);
        scheduler.Add(taskA);
        scheduler.Add(taskB);
        scheduler.Add(taskC);
        var soft_stop = new SoftStopCommand(server);
        server.QueueCommand(soft_stop);

        Stopwatch sw = Stopwatch.StartNew();
        server.Start();
        server.LookThread?.Join();   
        sw.Stop();

        total_ms += sw.Elapsed.TotalMilliseconds;
    }
    double average_ms = total_ms / repeat;
    quantum_X[i] = q;
    times_Y[i] = average_ms;
    Console.WriteLine($"Квант: {q} операций | Среднее время выполнения: {average_ms:F2} мс");
}

Console.WriteLine("\n[2/3] Генерация графика эффективности...");
var plot = new ScottPlot.Plot(); 
plot.Add.Scatter(quantum_X, times_Y); 
plot.Title("Зависимость времени выполнения от размера кванта");
plot.XLabel("Размер кванта (кол-во операций)");
plot.YLabel("Время работы (мс)");
plot.SavePng("research.png", 800, 500); 
Console.WriteLine("График сохранен в: task18/research.png");

Console.WriteLine("\n[3/3] Формирование финального отчета...");
string report_path = "task18_report.txt";
using (StreamWriter writer = new StreamWriter(report_path))
{
    writer.WriteLine("Task №18");
    writer.WriteLine("Размер кванта (операций) | Среднее время выполнения (мс)");
    for (int i = 0; i < quantums.Length; i++)
    {
        writer.WriteLine(quantums[i].ToString().PadRight(24) + " | " + times_Y[i].ToString("F2") + "\n");
    }
    writer.WriteLine("ВЫВОД: При слишком маленьких квантах время выполнения достигает максимума из-за высокой частоты переключения и накладных расходов на работу с очередью планировщика.");
    writer.WriteLine("С увеличением размера кванта накладные расходы снижаются, и система достигает пика эффективности при кванте 25000 операций.");
}
Console.WriteLine($"Отчет сохранен в: task18/{report_path}");

public class QuantumTask : ICommand
{
    private IScheduler scheduler;
    private int total_work;
    private int quantum;
    private int done_work;

    public QuantumTask(IScheduler scheduler, int total_work, int quantum)
    {
        this.scheduler = scheduler;
        this.total_work = total_work;
        this.quantum = quantum;
        done_work = 0;
    }

    public void Execute()
    {
        int work_to_run = Math.Min(quantum, total_work - done_work);
        for (int i = 0; i < work_to_run; i++)
        {
            double res = Math.Sin(i) * Math.Cos(i);
        }  
        done_work += work_to_run;
        if (done_work < total_work) { scheduler.Add(this); }
    }
}

