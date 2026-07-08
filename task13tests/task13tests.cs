using System;
using System.Collections.Generic;
using System.IO;
using task13; 

namespace task13tests;

public class StudentManagerTests
{
    private string GetTempFilePath()
    {
        return Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
    }

    [Fact]
    public void StudentManager_SuccessfulSaveAndLoad()
    {
        string file_path = GetTempFilePath();
        try
        {
            var student = new Student
            {
                FirstName = "Даниил",
                LastName = "Голяшев",
                BirthDate = new DateTime(2007, 12, 25),
                Grades = new List<Subject> { new Subject { Name = "Алгебра", Grade = 5 } }
            };
            StudentManager.SaveToFile(file_path, student);
            var result = StudentManager.LoadFromFile(file_path);

            Assert.Equal("Даниил", result.FirstName);
            Assert.Equal("Голяшев", result.LastName);
            Assert.Equal(new DateTime(2007, 12, 25), result.BirthDate);
        }
        finally
        {
            if (File.Exists(file_path)) File.Delete(file_path);
        }
    }

    [Fact]
    public void JsonIgnore_IgnoreNullValues()
    {
        string file_path = GetTempFilePath();
        try
        {
            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Иванов",
                BirthDate = new DateTime(2005, 10, 15),
                Grades = null 
            };

            StudentManager.SaveToFile(file_path, student);
            var result = File.ReadAllText(file_path);

            Assert.DoesNotContain("Grades", result);
            Assert.Contains("FirstName", result);
            Assert.Contains("LastName", result);
            Assert.Contains("BirthDate", result);
        }
        finally
        {
            if (File.Exists(file_path)) File.Delete(file_path);
        }
    }

    [Fact]
    public void Validate_ThrowsException_BadGrade()
    {
        string file_path = GetTempFilePath();
        try
        {
            var student = new Student
            {
                FirstName = "Пётр",
                LastName = "Петров",
                BirthDate = new DateTime(2006, 5, 20),
                Grades = new List<Subject> { new Subject { Name = "Физика", Grade = 100 } }
            };
            StudentManager.SaveToFile(file_path, student);
            var result = StudentManager.LoadFromFile(file_path);
            Assert.Fail("Метод должен был выбросить ArgumentException");
        }
        catch (Exception ex) { Assert.Contains($"Недопустимая оценка", ex.Message); } 
        finally
        {
            if (File.Exists(file_path)) File.Delete(file_path);
        }
    }

    [Fact]
    public void Validate_ThrowsException_EmptyFirstName()
    {
        string file_path = GetTempFilePath();
        try
        {
            var student = new Student
            {
                LastName = "Сидоров",
                BirthDate = new DateTime(2007, 11, 2)
            };

            StudentManager.SaveToFile(file_path, student);
            var result = StudentManager.LoadFromFile(file_path);
            Assert.Fail("Метод должен был выбросить ArgumentException");
        }
        catch (Exception ex) { Assert.Contains($"Имя студента не может быть пустым", ex.Message); } 
        finally
        {   
            if (File.Exists(file_path)) File.Delete(file_path);
        }
    }

    [Fact]
    public void Validate_ThrowsException_FutureBirthDate()
    {
        string file_path = GetTempFilePath();
        try
        {
            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Иванов",
                BirthDate = DateTime.Now.AddYears(10)
            };
            StudentManager.SaveToFile(file_path, student);
            var result = StudentManager.LoadFromFile(file_path);
            Assert.Fail("Метод должен был выбросить ArgumentException");
        }
        catch (Exception ex) { Assert.Contains($"Дата рождения не может быть в будущем", ex.Message); } 
        finally
        {
            if (File.Exists(file_path)) File.Delete(file_path);
        }
    }
}
