using System;
using task14;

namespace task14tests;

public class DefiniteIntegralTests
{
    [Fact]
    public void Solve_LinearFunction_SuccessfulIntegration()
    {
        var X = (double x) => x;

        double result = DefiniteIntegral.Solve(-1, 1, X, 1e-4, 2);
        
        Assert.Equal(0, result, 1e-4);
    }

    [Fact]
    public void Solve_SinusoidalFunction_SuccessfulIntegration()
    {
        var SIN = (double x) => Math.Sin(x);

        double result = DefiniteIntegral.Solve(-1, 1, SIN, 1e-5, 8);
        
        Assert.Equal(0, result, 1e-4);
    }

    [Fact]
    public void Solve_LinearFunction_LargeInterval_SuccessfulIntegration()
    {
        var X = (double x) => x;

        double result = DefiniteIntegral.Solve(0, 5, X, 1e-6, 8);
        
        Assert.Equal(12.5, result, 1e-5);
    }


    [Fact]
    public void Solve_ThrowsArgumentNullException_WhenFunctionIsNull()
    {
        Func<double, double>? NullFunction = null;
        try
        {
            DefiniteIntegral.Solve(0, 1, NullFunction, 1e-4, 2);
            Assert.Fail("Метод должен был выбросить ArgumentNullException");
        }
        catch (Exception ex) { Assert.Contains("Функция не может быть null", ex.Message); }
    }

    [Fact]
    public void Solve_ThrowsArgumentOutOfRangeException_WhenThreadsNumberIsZeroOrLess()
    {
        var X = (double x) => x;
        try
        {
            DefiniteIntegral.Solve(0, 1, X, 1e-4, 0);
            Assert.Fail("Метод должен был выбросить ArgumentOutOfRangeException");
        }
        catch (Exception ex) { Assert.Contains("Количество потоков должно быть больше нуля", ex.Message); }
    }

    [Fact]
    public void Solve_ThrowsArgumentOutOfRangeException_WhenStepIsZeroOrLess()
    {
        var X = (double x) => x;
        try
        {
            DefiniteIntegral.Solve(0, 1, X, -1e-4, 2);
            Assert.Fail("Метод должен был выбросить ArgumentOutOfRangeException");
        }
        catch (Exception ex) { Assert.Contains("Размер шага разбиения должен быть строго больше нуля", ex.Message); }
    }

    [Fact]
    public void Solve_ThrowsAggregateException_WhenFunctionIsBad()
    {
        Func<double, double> BadFunction = (double x) => throw new Exception();
        bool IsCaughtException = false;
        try
        {
            DefiniteIntegral.Solve(0, 1, BadFunction, 1e-4, 2);
        }
        catch (AggregateException) { IsCaughtException = true; }
        Assert.True(IsCaughtException);
    }
}
