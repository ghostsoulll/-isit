using System;
using System.Collections.Generic;

class Students       
{
    public int Id;
    public string Name;
    public int GroupId;     
}

class Groups        
{
    public int Id;
    public string Name;      
}

class Courses        
{
    public int Id;
    public string Name;     
}

class Progress      
{
    public int Id;
    public int StudentId;    
    public int CourseId;    
    public int Grade;       
    public DateTime Date;    
}

class Program
{
    static void Main()
    {
        
        List<Students> studentsList = new List<Students>();
        List<Groups> groupsList = new List<Groups>();
        List<Courses> coursesList = new List<Courses>();
        List<Progress> progressList = new List<Progress>();

        int nextStudentsId = 1;
        int nextGroupsId = 1;
        int nextCoursesId = 1;
        int nextProgressId = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("УНИВЕРСИТЕТ");
            Console.WriteLine("1. Добавить группу");
            Console.WriteLine("2. Добавить студента");
            Console.WriteLine("3. Добавить предмет");
            Console.WriteLine("4. Добавить успеваемость");
            Console.WriteLine("5. Средняя оценка студента");
            Console.WriteLine("6. Средняя оценка по группе");
            Console.WriteLine("7. Редактировать оценку");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;

            if (choice == "1")  
            {
                Groups newGroup = new Groups();
                newGroup.Id = nextGroupsId++;
                Console.Write("Название группы: ");
                newGroup.Name = Console.ReadLine();
                groupsList.Add(newGroup);
                Console.WriteLine("Группа добавлена!");
            }

            if (choice == "2")  
            {
                
                Console.WriteLine("\nСписок групп:");
                foreach (Groups g in groupsList)
                {
                    Console.WriteLine($"ID: {g.Id} | Название: {g.Name}");
                }
                
                Console.Write("\nВведите ID группы, в которую добавить студента: ");
                int groupId = int.Parse(Console.ReadLine());
                
                
                bool groupExists = false;
                foreach (Groups g in groupsList)
                {
                    if (g.Id == groupId)
                    {
                        groupExists = true;
                        break;
                    }
                }
                
                if (!groupExists)
                {
                    Console.WriteLine("Группа с таким ID не найдена!");
                    Console.ReadKey();
                    continue;  
                }
                
                
                Students newStudent = new Students();
                newStudent.Id = nextStudentsId++;
                Console.Write("Имя студента: ");
                newStudent.Name = Console.ReadLine();
                newStudent.GroupId = groupId;
                studentsList.Add(newStudent);
                
                Console.WriteLine("Студент добавлен!");
                Console.ReadKey();
            }
            if (choice == "3")  
            {
                Courses newCourses = new Courses();
                newCourses.Id = nextCoursesId++;
                Console.Write("Название предмета: ");
                newCourses.Name = Console.ReadLine();
                coursesList.Add(newCourses);
                Console.WriteLine("Предмет добавлен!");
            }
            if(choice == "4")
            {
                if (studentsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте студентов!");
                    Console.ReadKey();
                    continue;
                }
                if(coursesList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте предметы!");
                    Console.ReadKey();
                    continue;
                }

                foreach (Students s in studentsList)
                {
                    string groupName = "неизвестно";
                    foreach (Groups g in groupsList)
                    {
                        if (g.Id == s.GroupId)
                        {
                            groupName = g.Name;
                            break;
                        }
                    }
                    Console.WriteLine($"ID: {s.Id} | Имя: {s.Name} | Группа: {groupName}");
                }

                Console.Write("\nВведите ID студента: ");
                int studentId = int.Parse(Console.ReadLine());

                bool studentExists = false;  
                foreach (Students s in studentsList)
                {
                    if (s.Id == studentId)
                    {
                        studentExists = true;
                        break;
                    }
                }

                

                 if (!studentExists) 
                {
                    Console.WriteLine("Студент с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }
    
               
                Console.WriteLine("\nСписок предметов:");
                foreach (Courses c in coursesList)
                {
                    Console.WriteLine($"ID: {c.Id} | Название: {c.Name}");
                }

                Console.Write("\nВведите ID предмета: ");
                int courseId = int.Parse(Console.ReadLine());
                
               
                bool courseExists = false;
                foreach (Courses c in coursesList)
                {
                    if (c.Id == courseId)
                    {
                        courseExists = true;
                        break;
                    }
                }
                
                if (!courseExists)
                {
                    Console.WriteLine("Предмет с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                Console.Write("Введите оценку(2, 3, 4 или 5)");
                int grade = int.Parse(Console.ReadLine());

                Progress newProgress = new Progress();
                newProgress.Id = nextProgressId++;
                newProgress.StudentId = studentId;
                newProgress.CourseId = courseId;
                newProgress.Grade = grade;
                newProgress.Date = DateTime.Now;

                progressList.Add(newProgress);

                Console.WriteLine("Успеваемость добавлена!");
                Console.ReadKey();
            }
            if (choice == "5")
            {
                if (studentsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте студентов!");
                    Console.ReadKey();
                    continue;
                }

                if(progressList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте успеваемость!");
                    Console.ReadKey();
                    continue;
                }

                foreach (Students s in studentsList)
                {
                    string groupName = "неизвестно";
                    foreach (Groups g in groupsList)
                    {
                        if (g.Id == s.GroupId)
                        {
                            groupName = g.Name;
                            break;
                        }
                    }
                    Console.WriteLine($"ID: {s.Id} | Имя: {s.Name} | Группа: {groupName}");
                }

                Console.Write("\nВведите ID студента: ");
                int studentId = int.Parse(Console.ReadLine());

                bool studentExists = false;  
                string studentName = "";

                foreach (Students s in studentsList)
                {
                    if (s.Id == studentId)
                    {
                        studentExists = true;
                        studentName = s.Name;  
                        break;
                    }
                }

                if (!studentExists) 
                {
                    Console.WriteLine("Студент с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

                int sum = 0;
                int count = 0;
                foreach (Progress p in progressList)
                {
                    if (p.StudentId == studentId)
                    {
                        sum = sum + p.Grade;  
                        count++;
                    }
                }

                if (count == 0)
                {
                    Console.WriteLine($"У студента {studentName} пока нет оценок!");
                }
                else
                {
                    double average = (double)sum / count;
                    Console.WriteLine($"Средняя оценка студента {studentName}: {average:F2}");  
                }

                Console.ReadKey();


            }

            if (choice == "6")
            {
                
                if (groupsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте группы!");
                    Console.ReadKey();
                    continue;
                }
                if (studentsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте студентов!");
                    Console.ReadKey();
                    continue;
                }
                if (progressList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте успеваемость!");
                    Console.ReadKey();
                    continue;
                }

              
                Console.WriteLine("\nСписок групп:");
                foreach (Groups g in groupsList)
                {
                    Console.WriteLine($"ID: {g.Id} | Название: {g.Name}");
                }

                Console.Write("\nВведите ID группы: ");
                int groupId = int.Parse(Console.ReadLine());

                
                bool groupExists = false;
                string groupName = "";

                foreach (Groups g in groupsList)
                {
                    if (g.Id == groupId)
                    {
                        groupExists = true;
                        groupName = g.Name;
                        break;
                    }
                }

                if (!groupExists)
                {
                    Console.WriteLine("Группа с таким ID не найдена!");
                    Console.ReadKey();
                    continue;
                }

               
                List<int> studentIdsInGroup = new List<int>(); 

                foreach (Students s in studentsList)
                {
                    if (s.GroupId == groupId) 
                    {
                        studentIdsInGroup.Add(s.Id);
                    }
                }

                if (studentIdsInGroup.Count == 0)
                {
                    Console.WriteLine($"В группе {groupName} нет студентов!");
                    Console.ReadKey();
                    continue;
                }

        
                int sum = 0;
                int count = 0;

                foreach (Progress p in progressList)
                {
                    foreach (int sid in studentIdsInGroup)  
                    {
                        if (sid == p.StudentId)  
                        {
                            count++;
                            sum += p.Grade;
                            break;
                        }
                    }
                }

             
                if (count == 0)
                {
                    Console.WriteLine($"В группе {groupName} пока нет оценок!");
                }
                else
                {
                    double average = (double)sum / count;
                    Console.WriteLine($"Средняя оценка в группе {groupName}: {average:F2}");
                }

                Console.ReadKey();
            }

            if (choice == "7")
            {
                
                if (studentsList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте студентов!");
                    Console.ReadKey();
                    continue;
                }
                
               
                if (coursesList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте предметы!");
                    Console.ReadKey();
                    continue;
                }
                
                
                if (progressList.Count == 0)
                {
                    Console.WriteLine("Сначала добавьте успеваемость!");
                    Console.ReadKey();
                    continue;
                }

             
                Console.WriteLine("\nСписок студентов:");
                foreach (Students s in studentsList)
                {
                    string groupName = "неизвестно";
                    foreach (Groups g in groupsList)
                    {
                        if (g.Id == s.GroupId)
                        {
                            groupName = g.Name;
                            break;
                        }
                    }
                    Console.WriteLine($"ID: {s.Id} | Имя: {s.Name} | Группа: {groupName}");
                }

                Console.Write("\nВведите ID студента: ");
                int studentId = int.Parse(Console.ReadLine());

                
                bool studentExists = false;
                string studentName = "";
                
                foreach (Students s in studentsList)
                {
                    if (s.Id == studentId)
                    {
                        studentExists = true;
                        studentName = s.Name;
                        break;
                    }
                }
                
                if (!studentExists)
                {
                    Console.WriteLine("Студент с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

         
                Console.WriteLine("\nСписок предметов:");
                foreach (Courses c in coursesList)
                {
                    Console.WriteLine($"ID: {c.Id} | Название: {c.Name}");
                }

                Console.Write("\nВведите ID предмета: ");
                int courseId = int.Parse(Console.ReadLine());

               
                bool courseExists = false;
                string courseName = "";
                
                foreach (Courses c in coursesList)
                {
                    if (c.Id == courseId)
                    {
                        courseExists = true;
                        courseName = c.Name;
                        break;
                    }
                }
                
                if (!courseExists)
                {
                    Console.WriteLine("Предмет с таким ID не найден!");
                    Console.ReadKey();
                    continue;
                }

            
                Progress foundProgress = null;
                
                foreach (Progress p in progressList)
                {
                    if (p.StudentId == studentId && p.CourseId == courseId)
                    {
                        foundProgress = p;
                        break;
                    }
                }
                
                if (foundProgress == null)
                {
                    Console.WriteLine($"У студента {studentName} нет оценки по предмету {courseName}!");
                    Console.WriteLine("Сначала добавьте оценку через пункт 4.");
                }
                else
                {
                    Console.WriteLine($"Текущая оценка: {foundProgress.Grade}");
                    Console.Write("Введите новую оценку (2, 3, 4 или 5): ");
                    int newGrade = int.Parse(Console.ReadLine());
                    
                    foundProgress.Grade = newGrade;
                    foundProgress.Date = DateTime.Now;  
                    
                    Console.WriteLine($"Оценка изменена на {newGrade}!");
                }
                
                Console.ReadKey();
            }

                
        }

    }

}
