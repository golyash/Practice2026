using System;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using CommandLib;
using task17;

int[] task_counts_X = { 1, 2, 3, 4, 5 };
double[] times_Y = new double[task_counts_X.Length];
Console.WriteLine("[1/4] Анализ влияния кол-ва одновременно запущенных задач на время их выполнения:");
for (int i = 0; i < task_counts_X.Length; i++)
{
    int cur_task_count = task_counts_X[i];
    int repeat = 7;
    double total_ms = 0;
    for (int r = 0; r < repeat; r++)
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var tracker = new TaskTracker();
        for (int id = 1; id <= cur_task_count; id++)
        {
            var cmd = new TestCommand(id, scheduler, 3, false, tracker.Increment);
            scheduler.Add(cmd);
        }
        Stopwatch sw = Stopwatch.StartNew();
        server.Start();
        while (tracker.FinishedCount < cur_task_count) { Thread.Sleep(1); }
        sw.Stop();
        total_ms += sw.Elapsed.TotalMilliseconds;
        var hard_stop = new HardStopCommand(server);
        server.QueueCommand(hard_stop);
        server.LookThread?.Join();
    }
    double average_ms = total_ms / repeat;
    times_Y[i] = average_ms;
    Console.WriteLine($"Количество параллельных задач: {cur_task_count} | Время: {average_ms:F2} мс");
}

Console.WriteLine("\n[2/4] Генерация графика эффективности...");
var plot = new ScottPlot.Plot();
plot.Add.Scatter(task_counts_X, times_Y);
plot.Title("Распределение нагрузки в Round Robin планировщике");
plot.XLabel("Количество одновременно выполняемых задач (ед)");
plot.YLabel("Общее время выполнения (мс)");
plot.SavePng("research.png", 800, 500);
Console.WriteLine("График сохранен в: task19/research.png");

Console.WriteLine("\n[3/4] Выполнение 5 экземпляров TestCommand 3 раза, с последующей остановкой потока с помощью HardStop:");
var demo_scheduler = new RoundRobinScheduler();
var demo_server = new ServerThread(demo_scheduler);
var demo_tracker = new TaskTracker();
for (int id = 1; id <= 5; id++)
{
    var demo_command = new TestCommand(id, demo_scheduler, 3, true, demo_tracker.Increment);
    demo_scheduler.Add(demo_command);
}
demo_server.Start();
while (demo_tracker.FinishedCount < 5) { Thread.Sleep(1); }
var final_hard_stop = new HardStopCommand(demo_server);
demo_server.QueueCommand(final_hard_stop);
demo_server.LookThread?.Join();

Console.WriteLine("\n[4/4] Формирование финального отчета...");
string report_path = "task19_report.txt";
using (StreamWriter writer = new StreamWriter(report_path))
{
    writer.WriteLine("Task №19");
    writer.WriteLine("Количество задач (ед) | Время выполнения (мс)");
    for (int i = 0; i < task_counts_X.Length; i++)
    {
        writer.WriteLine(task_counts_X[i].ToString().PadRight(22) + "|" + times_Y[i].ToString("F2"));
    }
    writer.WriteLine("ВЫВОД:");
    writer.WriteLine("Реализован механизм квантования для длительных операций.");
    writer.WriteLine("Команда не блокирует поток сервера монопольно, а выполняет фиксированную");
    writer.WriteLine("часть работы и передобавляет себя в конец очереди планировщика.");
}
Console.WriteLine($"Отчет сохранен в: task19/{report_path}");

public class TestCommand : ICommand
{
    private int id;
    private IScheduler scheduler;
    private int total_steps;
    private bool recording;
    private  Action finished; 
    private int counter = 0;

    public TestCommand(int id, IScheduler scheduler, int total_steps, bool recording, Action finished)
    {
        this.id = id;
        this.scheduler = scheduler;
        this.total_steps = total_steps;
        this.recording = recording;
        this.finished = finished;
    }

    public void Execute()
    {
        if (recording) { Console.WriteLine($"Поток {id} вызов {++counter}"); }
        else { counter++; }

        for (int i = 0; i < 500000; i++)
        {
            double res = Math.Sin(i) * Math.Cos(i);
        }
        if (counter < total_steps) { scheduler.Add(this); }
        else { finished(); }
    }
}

public class TaskTracker
{
    private int finished_count = 0;
    private object lock_obj = new();
    public int FinishedCount
    {
        get
        {
            lock(lock_obj) { return finished_count; }
        }
    }
    public void Increment()
    {
        lock(lock_obj) { finished_count++; }
    }

}
