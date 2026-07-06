using task09;
namespace task09tests;

public class MetadataLibRunnerTests
{
    [Fact]
    public void Main_EmptyArgument_PrintErrorMessage()
    {
        var original_output = Console.Out;
        var console_output = new StringWriter();
        Console.SetOut(console_output);
        try
        {
            string[] args = Array.Empty<string>();
            MetadataLibRunner.Main(args);

            string result = console_output.ToString();
            Assert.Equal("Ошибка: Укажите путь к dll-файлу библиотеки в качестве аргумента\n", result);
        }
        finally { Console.SetOut(original_output); }
    }

    [Fact]
    public void Main_FileNotFound_PrintErrorMessage()
    {
        var original_output = Console.Out;
        var console_output = new StringWriter();
        Console.SetOut(console_output);
        try
        {
            string[] args = new[] { "./FileSystemCommands/bin/Debug/net8.0/NoExistentFile.dll" };
            MetadataLibRunner.Main(args);

            string result = console_output.ToString();
            Assert.Equal($"Ошибка: Файл по пути {args[0]} не найден\n", result);
        }
        finally { Console.SetOut(original_output); }
    }

    [Fact]
    public void Main_ValidAssembly_SuccessfullyAnalyzesMetadata1()
    {
        var original_output = Console.Out;
        using var console_output = new StringWriter();
        Console.SetOut(console_output);
        try
        {
            string base_directory = AppDomain.CurrentDomain.BaseDirectory;
            string dll_path = Path.GetFullPath(Path.Combine(base_directory, "..", "..", "..", "..", "FileSystemCommands", "bin", "Debug", "net8.0", "FileSystemCommands.dll"));
            string[] args = new[] { dll_path };
            MetadataLibRunner.Main(args);

            string result = console_output.ToString();
            Assert.Contains("Анализ сборки: FileSystemCommands", result);
            Assert.Contains("Класс: DirectorySizeCommand", result);
            Assert.Contains("Класс: FindFilesCommand", result);
            Assert.Contains("Методы:", result);
            Assert.Contains("Void Execute()", result);
            Assert.Contains("Атрибуты класса:", result);
            Assert.Contains("[DisplayNameAttribute] (Команда подсчёта размера директории)", result);
            Assert.Contains("[VersionAttribute] (1.0)", result);
            Assert.Contains("[DisplayNameAttribute] (Команда поиска файлов по маске)", result);
            Assert.Contains("[VersionAttribute] (1.1)", result);
            Assert.Contains("Конструкторы:", result);
            Assert.Contains("DirectorySizeCommand(String directory_path)", result);
            Assert.Contains("FindFilesCommand(String directory_path, String search_pattern)", result);
        }
        finally { Console.SetOut(original_output); }
    }

    [Fact]
    public void Main_ValidAssembly_SuccessfullyAnalyzesMetadata2()
    {
        var original_output = Console.Out;
        using var console_output = new StringWriter();
        Console.SetOut(console_output);
        try
        {
            string base_directory = AppDomain.CurrentDomain.BaseDirectory;
            string dll_path = Path.GetFullPath(Path.Combine(base_directory, "..", "..", "..", "..", "task04", "bin", "Debug", "net8.0", "task04.dll"));
            string[] args = new[] { dll_path };
            MetadataLibRunner.Main(args);

            string result = console_output.ToString();
            Assert.Contains("Анализ сборки: task04", result);
            Assert.Contains("Класс: Fighter", result);
            Assert.Contains("Класс: Cruiser", result);
            Assert.Contains("Класс: SpecialMission", result);
            Assert.Contains("Методы:", result);
            Assert.Contains("Void MoveForward()", result);
            Assert.Contains("Void Rotate(Int32 angle)", result);
            Assert.Contains("Void Fire()", result);
            Assert.Contains("Void StartMission()", result);
            Assert.Contains("Void StartAttack()", result);
            Assert.Contains("Атрибуты класса:", result);
            Assert.Contains("[NullableContextAttribute]", result);
            Assert.Contains("[NullableAttribute]", result);
            Assert.Contains("Конструкторы:", result);
            Assert.Contains("SpecialMission(ISpaceship spaceship)", result);
        }
        finally { Console.SetOut(original_output); }
    }
}
