using System;
using System.Collections.Concurrent;
using System.Threading;
using CommandLib;

namespace task17;

public class ThreadStopException : Exception { }
 
public static class ExceptionHandler
{
    public static void Handle(Exception ex, ICommand command)
    {
        Console.WriteLine($"Команда {command.GetType().Name} выбросила исключение: {ex.Message}");
    }
}

public interface IScheduler
{
    bool HasCommand();
    ICommand Select();
    void Add(ICommand cmd);
}

public class RoundRobinScheduler : IScheduler
{
    private Queue<ICommand> tasks = new();
    private object lock_obj = new();
    public bool HasCommand()
    {
        lock (lock_obj) { return tasks.Count > 0; }
    }
    public ICommand Select()
    {
        lock (lock_obj)
        {
            if (tasks.Count == 0) { throw new InvalidOperationException("Планировщик пуст"); }
            return tasks.Dequeue();
        }
    }
    public void Add(ICommand cmd)
    {
        lock (lock_obj)
        {
            tasks.Enqueue(cmd);
        }
    }
}

public class ServerThread
{
    private BlockingCollection<ICommand> queue = new();
    private IScheduler scheduler;
    private object locker = new();
    private Thread? thread;
    private Action current_behavior;
    public Thread? LookThread { get {return thread; } }

    public ServerThread(IScheduler scheduler) 
    { 
        this.scheduler = scheduler;
        current_behavior = NormalBehavior; 
    }

    public void QueueCommand(ICommand command) 
    {
        queue.Add(command);
        lock (locker) { Monitor.Pulse(locker); }
    }

    public void Start()
    {
        thread = new Thread(Run);
        thread.Start();
    }

    public void UpdateBehavior(Action new_behavior) { current_behavior = new_behavior; }

    private void Run()
    {
        while (true)
        {
            try { current_behavior(); }
            catch (ThreadStopException) { break; }
        }
    }

    private void NormalBehavior()
    {
        ICommand? command = null;
        lock (locker)
        {
            while (queue.Count == 0 && !scheduler.HasCommand()) { Monitor.Wait(locker); }
            if (queue.TryTake(out command)) { }
            else if (scheduler.HasCommand()) { command = scheduler.Select(); }
        }
        if (command != null) { ExecuteCommand(command); }
    }

    public void ToEmptyBehavior()
    {
        ICommand? command = null;
        lock (locker)
        {
            if (queue.TryTake(out command)) { }
            else if (scheduler.HasCommand()) { command = scheduler.Select(); }
            else { throw new ThreadStopException(); }
        }
        if (command != null) { ExecuteCommand(command); }
    }

    private void ExecuteCommand(ICommand command)
    {
        try { command.Execute(); }
        catch (Exception ex) { ExceptionHandler.Handle(ex, command); }
    }
}

public class HardStopCommand : ICommand
{
    private readonly ServerThread server_thread;

    public HardStopCommand(ServerThread server_thread)
    {
        this.server_thread = server_thread;
    }

    public void Execute()
    {
        if (Thread.CurrentThread != server_thread.LookThread) { throw new InvalidOperationException("Команда HardStop может быть выполнена только внутри целевого потока"); }
        server_thread.UpdateBehavior(() => throw new ThreadStopException());
    }
}

public class SoftStopCommand : ICommand
{
    private readonly ServerThread server_thread;

    public SoftStopCommand(ServerThread server_thread)
    {
        this.server_thread = server_thread;
    }

    public void Execute()
    {
        if (Thread.CurrentThread != server_thread.LookThread) { throw new InvalidOperationException("Команда SoftStop может быть выполнена только внутри целевого потока"); }
        server_thread.UpdateBehavior(server_thread.ToEmptyBehavior);
    }
}
