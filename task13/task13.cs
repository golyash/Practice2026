using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

namespace task13;

public class Subject
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}

public class Student
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    [JsonConverter(typeof(CustomDateTimeConverter))]
    public DateTime BirthDate { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<Subject>? Grades { get; set; }
}

public class CustomDateTimeConverter : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-dd";

    public override void Write(Utf8JsonWriter writer, DateTime date, JsonSerializerOptions options)
    {
        writer.WriteStringValue(date.ToString(Format, CultureInfo.InvariantCulture));
    }

    public override DateTime Read(ref Utf8JsonReader reader, Type type_to_convert, JsonSerializerOptions options)
    {
        string? date_string = reader.GetString();
        if (DateTime.TryParseExact(date_string, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }
        throw new JsonException($"Ошибка: Ожидался формат даты: {Format}");
    }
}

public static class StudentManager
{
    public static void SaveToFile(string file_path, Student student)
    {
        if (student == null) throw new ArgumentNullException("Студент не может быть null");
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(student, options);
        File.WriteAllText(file_path, json);
    }

    public static Student LoadFromFile(string file_path)
    {
        if (!File.Exists(file_path)) throw new FileNotFoundException("Файл не найден");
        string json = File.ReadAllText(file_path);
        Student? student = JsonSerializer.Deserialize<Student>(json);
        if (student == null) throw new JsonException("Не удалось обработать JSON");
        Validate(student);
        return student;
    }

    private static void Validate(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FirstName)) throw new ArgumentException("Имя студента не может быть пустым");
        if (string.IsNullOrWhiteSpace(student.LastName)) throw new ArgumentException("Фамилия студента не может быть пустой");
        if (student.BirthDate > DateTime.Now) throw new ArgumentException("Дата рождения не может быть в будущем");
        if (student.Grades != null)
        {
            foreach (var subject in student.Grades)
            {
                if (string.IsNullOrWhiteSpace(subject.Name)) throw new ArgumentException("Название предмета не должно быть пустым");
                if (subject.Grade < 1 || subject.Grade > 5) throw new ArgumentException($"Недопустимая оценка: {subject.Grade}");
            }
        }
    }
}
