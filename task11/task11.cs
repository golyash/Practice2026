using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace task11;

public interface ICalculator
{
    int Add(int a, int b);
    int Minus(int a, int b);
    int Mul(int a, int b);
    int Div(int a, int b);
}

public static class ClassGenerator
{
    public static ICalculator CreateCalculator(string original_code)
    {
        if (string.IsNullOrWhiteSpace(original_code)) throw new ArgumentException("Исходный код не может быть пустым или состоять только из пробелов");
        if (!original_code.Contains("public class Calculator")) throw new ArgumentException("В исходном коде не найдена сигнатура public class Calculator => модификация невозможна");
        string modified_code = original_code.Replace("public class Calculator", "public class Calculator : task11.ICalculator");

        var syntax_tree = CSharpSyntaxTree.ParseText(modified_code);

        var references = new List<MetadataReference>
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(ICalculator).Assembly.Location) 
        };

        string runtime_path = Path.Combine(Path.GetDirectoryName(typeof(object).Assembly.Location)!, "System.Runtime.dll");
        if (File.Exists(runtime_path))
        {
            references.Add(MetadataReference.CreateFromFile(runtime_path));
        }

        var compilation = CSharpCompilation.Create($"DynamicAssembly_{Guid.NewGuid():N}", new[] { syntax_tree }, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using var memory_stream = new MemoryStream();
        var result = compilation.Emit(memory_stream);
        if (!result.Success)
        {
            var errors = string.Join(Environment.NewLine, result.Diagnostics);
            throw new Exception($"Ошибка динамической компиляции:\n{errors}");
        }

        memory_stream.Seek(0, SeekOrigin.Begin);
        var assembly = AssemblyLoadContext.Default.LoadFromStream(memory_stream);

        var calculator_type = assembly.GetType("Calculator");
        if (calculator_type == null)
        {
            throw new Exception("Класс Calculator не найден в скомпилированной сборке");
        }
        if (Activator.CreateInstance(calculator_type) is ICalculator instance) return instance;
        throw new Exception("Не удалось создать экзкмпляр Calculator");
    }
}
