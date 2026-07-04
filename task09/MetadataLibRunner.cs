using System.Reflection;
namespace task09;

public class MetadataLibRunner
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: Укажите путь к dll-файлу библиотеки в качестве аргумента");
            Console.ResetColor();
            return;
        }

        string dll_path = args[0];
        if (!File.Exists(dll_path))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: Файл по пути {dll_path} не найден");
            Console.ResetColor();
            return;
        }

        try
        {
            Assembly assembly = Assembly.LoadFrom(dll_path);
            Console.WriteLine($"Анализ сборки: {assembly.GetName().Name}");
            var classes = assembly.GetTypes().Where(t => t.IsClass);
            foreach (Type type in classes)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"Класс: {type.Name}");
                Console.ResetColor();

                var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
                if (methods.Any())
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("  Методы:");
                    Console.ResetColor();
                    foreach (MethodInfo method in methods)
                    {
                        var parameters = method.GetParameters()
                            .Select(p => $"{p.ParameterType.Name} {p.Name}");
                        Console.Write($"    - {method.ReturnType.Name} {method.Name}({string.Join(", ", parameters)})");

                        var method_attributes = method.GetCustomAttributes(false);
                        if (method_attributes.Any())
                        {
                            var attributes_names = method_attributes.Select(a => $"[{a.GetType().Name} {GetAttributeValues(a)}]");
                            Console.Write($"   --> Обозначен атрибутами: {string.Join(", ", attributes_names)}");
                        }
                        Console.WriteLine();
                    }
                }

                var class_attributes = type.GetCustomAttributes(false);
                if (class_attributes.Any())
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("  Атрибуты класса:");
                    Console.ResetColor();
                    foreach (var attribute in class_attributes)
                    {
                        Console.WriteLine($"    - [{attribute.GetType().Name}] {GetAttributeValues(attribute)}");
                    }
                }

                var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                if (constructors.Any())
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("  Конструкторы:");
                    Console.ResetColor();
                    foreach (ConstructorInfo constructor in constructors)
                    {
                        var parameters = constructor.GetParameters()
                            .Select(p => $"{p.ParameterType.Name} {p.Name}");
                        
                        Console.WriteLine($"    - {type.Name}({string.Join(", ", parameters)})");
                    }
                }
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка при анализе метаданных: {ex.Message}");
        }
    }

    private static string GetAttributeValues(object attribute)
    {
        Type attribute_type = attribute.GetType();

        if (attribute_type.Name == "DisplayNameAttribute")
        {
            var property = attribute_type.GetProperty("DisplayName");
            return $"({property?.GetValue(attribute)})";
        }
        if (attribute_type.Name == "VersionAttribute")
        {
            var major = attribute_type.GetProperty("Major");
            var minor = attribute_type.GetProperty("Minor");
            return $"({major?.GetValue(attribute)}.{minor?.GetValue(attribute)})";
        }
        return "";
    }
}
