using System;
using System.Threading;
using CommandLib;
using task17;

namespace task17tests;

public class ServerThreadTests
{
    private class TestCommand : ICommand
    {
        public bool WasExecuted { get; set; } = false;
        public void Execute() 
        { 
            WasExecuted = true; 
        }
    }

    private class BrokenCommand : ICommand
    {
        public void Execute() 
        { 
            throw new DivideByZeroException("Преднамеренная ошибка"); 
        }
    }

    [Fact]
    public void HardStop_ServerShutdownAndIgnoresRemainingCommands()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var before_command = new TestCommand();
        var hard_stop = new HardStopCommand(server);
        var after_command = new TestCommand();
        server.QueueCommand(before_command);
        server.QueueCommand(hard_stop);
        server.QueueCommand(after_command);

        server.Start();
        Thread.Sleep(100);

        Assert.True(before_command.WasExecuted);
        Assert.False(after_command.WasExecuted);
    }

    [Fact]
    public void SoftStop_ServerShutdownAndExecutesAllCommands()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var before_command = new TestCommand();
        var soft_stop = new SoftStopCommand(server);
        var after_command = new TestCommand();
        server.QueueCommand(before_command);
        server.QueueCommand(soft_stop);
        server.QueueCommand(after_command);

        server.Start();
        Thread.Sleep(100);

        Assert.True(before_command.WasExecuted);
        Assert.True(after_command.WasExecuted);
    }

    [Fact]
    public void HardStop_ThrowsInvalidOperationException_WhenCalledFromWrongThread()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var hard_stop = new HardStopCommand(server);
        try
        {
            hard_stop.Execute();    
            Assert.Fail("Метод должен был выбросить InvalidOperationException");
        }
        catch (InvalidOperationException ex) { Assert.Equal("Команда HardStop может быть выполнена только внутри целевого потока", ex.Message); }
    }

    [Fact]
    public void SoftStop_ThrowsInvalidOperationException_WhenCalledFromWrongThread()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var soft_stop = new SoftStopCommand(server);
        try
        {
            soft_stop.Execute();
            Assert.Fail("Метод должен был выбросить InvalidOperationException");
        }
        catch (InvalidOperationException ex) { Assert.Equal("Команда SoftStop может быть выполнена только внутри целевого потока", ex.Message); }
    }

    [Fact]
    public void Server_ShouldNotCrash_WhenCommandThrowsException()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var broken_command = new BrokenCommand(); 
        var test_commamd = new TestCommand();       
        var hard_stop = new HardStopCommand(server); 
        server.QueueCommand(broken_command);
        server.QueueCommand(test_commamd);
        server.QueueCommand(hard_stop);

        server.Start();
        Thread.Sleep(100);

        Assert.True(test_commamd.WasExecuted);
    }
}
