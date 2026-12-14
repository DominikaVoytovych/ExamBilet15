using ExamBilet15;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("---Білет 15---");

Student original = new Student("Влад", 16, "21-КН", new List<int> { 10, 9, 11 });

Student copy = new Student(original); // створення копії студента

copy.Name = "Вова";  // зміна імені копії
copy.Grades.Add(12); // додавання нової оцінки до копії

//виведення інформації
Console.WriteLine("Оригінал:");
original.ShowInfo();

Console.WriteLine("Копія:");
copy.ShowInfo();
