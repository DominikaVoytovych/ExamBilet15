using System;
using System.Collections.Generic;
using System.Text;

namespace ExamBilet15;

public class Student
{
    public string Name { get; set; } //властивіть Name
    public int Age { get; set; } //властивість Age
    public string Group { get; set; } //властивість Group
    public List<int> Grades { get; set; } //властивість Grades

    //конструктор
    public Student(string name, int age, string group, List<int> grades)
    {
        //ініціалізація властивостей
        Name = name; 
        Age = age;
        Group = group;
        Grades = new List<int>(grades);
    }

    //конструктор копіювання
    public Student(Student other)
    {
        //перевірка на null
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        Name = other.Name;
        Age = other.Age;
        Group = other.Group;
        Grades = new List<int>(other.Grades);
    }

    //метод для виведення інформації про студента
    public void ShowInfo()
    {
        Console.WriteLine($"Студент: {Name}, вік: {Age}, група: {Group}, оцінки: [{string.Join(", ", Grades)}]");
    }
}
