using System;
using task11;

namespace task11tests;

public class CalculatorTests
{
    private const string ValidCode = @"
    public class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Minus(int a, int b) => a - b;
        public int Mul(int a, int b) => a * b;
        public int Div(int a, int b) => a / b;
    }";

    private const string BrokenCode = @"
    public class Calculator
    {
        public int Add(int a, int b) => a + b
    }";

    private const string WrongClassCode = @"
    public class MyCalculator
    {
        public int Add(int a, int b) => a + b;
    }";

    [Fact]
    public void CreateCalculator_ShouldCompileAndExecuteMethodsCorrectly_WhenCodeIsValid()
    {
        ICalculator calculator = ClassGenerator.CreateCalculator(ValidCode);

        Assert.Equal(15, calculator.Add(12, 3));
        Assert.Equal(7, calculator.Minus(10, 3));
        Assert.Equal(18, calculator.Mul(2, 9));
        Assert.Equal(2, calculator.Div(6, 3));
    }

    [Fact]
    public void CreateCalculator_ShouldThrowException_WhenCodeHasSyntaxErrors()
    {
        try
        {
            ClassGenerator.CreateCalculator(BrokenCode);
            Assert.Fail("Компилятор должен был выдать ошибку из-за неправильного синтаксиса, но скомпилировал его успешно");
        }
        catch (Exception ex) { Assert.Contains("Ошибка динамической компиляции", ex.Message); }
    }

    [Fact]
    public void CreateCalculator_ShouldThrowArgumentException_WhenCodeIsEmpty()
    {
        string empty_code = "    ";
        try
        {
            ClassGenerator.CreateCalculator(empty_code);
            Assert.Fail("Метод должен был выбросить ArgumentException на пустую строку, но пропустил её");
        }
        catch (ArgumentException ex) { Assert.Contains("Исходный код не может быть пустым", ex.Message); }
    }

    [Fact]
    public void CreateCalculator_ShouldThrowArgumentException_WhenClassSignatureIsIncorrect()
    {  
        try
        {
            ClassGenerator.CreateCalculator(WrongClassCode);
            Assert.Fail("Метод должен был выбросить ArgumentException, так как класс называется не Calculator.");
        }
        catch (ArgumentException ex) { Assert.Contains("не найдена сигнатура public class Calculator", ex.Message); }
    }
}
