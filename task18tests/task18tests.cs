using System;
using System.Collections.Generic;
using System.Threading;
using CommandLib;
using task17;

namespace task18tests;

public class ServerThreadTests
{
    private class StepTestCommand : ICommand
    {
        private IScheduler scheduler;
        private string name;
        private List<string> log;
        private int steps_remaining;

        public StepTestCommand(IScheduler scheduler, string name, int steps, List<string> log)
        {
            this.scheduler = scheduler;
            this.name = name;
            this.steps_remaining = steps;
            this.log = log;
        }
        public void Execute()
        {
            if (steps_remaining > 0)
            {
                log.Add(name + "_Step" + steps_remaining);
                steps_remaining--;
                if (steps_remaining > 0) { scheduler.Add(this); }
            }
        }
    }

    private class TestCommand : ICommand
    {
        public bool WasExecuted { get; set; } = false;
        public void Execute() 
        { 
            WasExecuted = true; 
        }
    }

    [Fact]
    public void Scheduler_ShouldExecuteInRoundRobinOrder_СorrectDistribution()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
        var log = new List<string>();
        var taskA = new StepTestCommand(scheduler, "A", 2, log);
        var taskB = new StepTestCommand(scheduler, "B", 2, log);
        scheduler.Add(taskA);
        scheduler.Add(taskB);
        var soft_stop = new SoftStopCommand(server);
        server.QueueCommand(soft_stop);

        server.Start();
        Thread.Sleep(100);

        Assert.Equal(4, log.Count);
        Assert.Equal("A_Step2", log[0]);
        Assert.Equal("B_Step2", log[1]);
        Assert.Equal("A_Step1", log[2]);
        Assert.Equal("B_Step1", log[3]);
    }

    [Fact]
    public void Server_ShouldStopCorrectly_WhenQueueIsEmpty()
    {   
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);
    
        server.Start();
        Thread.Sleep(100); 
        var soft_stop = new SoftStopCommand(server);
        server.QueueCommand(soft_stop);
        bool finished = false;
        if (server.LookThread != null) { finished = server.LookThread.Join(2000);}
    
        Assert.True(finished);
    }

    [Fact]
    public void Server_ShouldWakeUpAndExecuteTask_WhenTaskAddedToEmptyScheduler()
    {
        var scheduler = new RoundRobinScheduler();
        var server = new ServerThread(scheduler);

        server.Start();
        Thread.Sleep(100);
        var test_commamd = new TestCommand();
        scheduler.Add(test_commamd);
        Thread.Sleep(100);
        var soft_stop = new SoftStopCommand(server);
        server.QueueCommand(soft_stop);
        server.LookThread?.Join(1000);

        Assert.True(test_commamd.WasExecuted);
    }
}
