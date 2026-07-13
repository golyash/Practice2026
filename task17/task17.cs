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

public class ServerThread
{
    private BlockingCollection<ICommand> queue = new();
    private Thread? thread;
    private Action current_behavior;
    public Thread? LookThread { get {return thread; } }

    public ServerThread() { current_behavior = NormalBehavior; }

    public void QueueCommand(ICommand command) { queue.Add(command); }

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
        ICommand command = queue.Take(); 
        ExecuteCommand(command);
    }

    public void ToEmptyBehavior()
    {
        if (queue.TryTake(out var command)) { ExecuteCommand(command); }
        else { throw new ThreadStopException(); }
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
