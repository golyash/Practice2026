using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CommandLib;
using task07;

namespace task10;

public class PluginRunner
{
    static void Main()
    {
        string base_directoty = AppDomain.CurrentDomain.BaseDirectory;
        try
        {
            List<Type> classes_types = SearchDll(base_directoty);
            Dictionary<Type, List<Type>> graph_dependencies = GetDependencyGraph(classes_types);
            List<Type> sorted_plugins = SortPlugins(graph_dependencies);
            RunPlugins(sorted_plugins);
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Ошибка системы]: {ex.Message}");
            Console.ResetColor();
        }
    }
    
    static List<Type> SearchDll(string directory_path)
    {
        var classes_types = new List<Type>();
        string[] dll_files = Directory.GetFiles(directory_path, "*.dll");
        foreach (var dll in dll_files)
        {
            try
            {
                Assembly assembly = Assembly.LoadFrom(dll);
                foreach (Type type in assembly.GetTypes())
                {
                    if (type.GetCustomAttribute<PluginLoadAttribute>() != null)
                    {
                        classes_types.Add(type);
                    }
                }
            }
            catch {}
        }
        return classes_types;
    }

    public static Dictionary<Type, List<Type>> GetDependencyGraph(List<Type> classes_types)
    {
        var graph_dependencies = new Dictionary<Type, List<Type>>();
        foreach (var classes_type in classes_types)
        {
            graph_dependencies[classes_type] = new List<Type>();
            var attribute = classes_type.GetCustomAttribute<PluginLoadAttribute>();
            if (attribute?.Dependencies != null)
            {
                foreach (var depndencies_name in attribute.Dependencies)
                {
                    var dependency_type = classes_types.Find(p => p.Name == depndencies_name);
                    if (dependency_type != null)
                    {
                        graph_dependencies[classes_type].Add(dependency_type);
                    }
                    else throw new Exception($"Плагин {classes_type.Name} требует зависимость {depndencies_name}, но она не найдена");
                }
            }
        }
        return graph_dependencies;
    }

    public static List<Type> SortPlugins(Dictionary<Type, List<Type>> graph_dependencies)
    {
        var sorted_plugins = new List<Type>();
        var visited = new Dictionary<Type, bool>();

        foreach (var plugin in graph_dependencies.Keys)
        {
            Visit(plugin, graph_dependencies, visited, sorted_plugins);
        }
        return sorted_plugins;
    }

    static void Visit(Type plugin, Dictionary<Type, List<Type>> graph_dependencies, Dictionary<Type, bool> visited, List<Type> sorted_plugins)
    {
        if (visited.TryGetValue(plugin, out bool is_fully_visited))
        {
            if (!is_fully_visited) throw new Exception($"Найдена циклическая зависимость в компоненте {plugin.Name}");
            return;
        }
        visited[plugin] = false;
        foreach (var dependency in graph_dependencies[plugin])
        {
            Visit(dependency, graph_dependencies, visited, sorted_plugins);
        }
        visited[plugin] = true;
        sorted_plugins.Add(plugin);
    }

    static void RunPlugins(List<Type> sorted_plugins)
    {
        foreach (var type in sorted_plugins)
        {
            Console.WriteLine($"Запуск: {type.Name}");
            var instance = Activator.CreateInstance(type);
            var method = type.GetMethod("Execute");
            if (method != null)
            {
                method.Invoke(instance, null);
            }
        }
    }
}
