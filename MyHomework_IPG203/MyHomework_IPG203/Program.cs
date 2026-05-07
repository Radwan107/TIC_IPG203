using System;
using StudentManagement;

class Program
{
    static void Main(string[] args)
    {
        PersonManager manager = new PersonManager();

        // إضافة بيانات جاهزة للتجربة
        manager.AddPerson(new Student("Omar", 20, 1.8, "First Year"));
        manager.AddPerson(new Student("Lama", 21, 3.2, "Second Year"));
        manager.AddPerson(new Teacher("Rami", 40, "Math", 10));
        manager.AddPerson(new Staff("Lina", 30, "Registration"));

        int choice = -1;

        do
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("        Student Management System    ");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Add New Person");
            Console.WriteLine("2. Show All Persons");
            Console.WriteLine("3. Check Low GPA Students");
            Console.WriteLine("4. Exit");
            Console.WriteLine("------------------------------------");
            Console.Write("Enter your choice: ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out choice))
            {
                switch (choice)
                {
                    case 1:
                        AddNewPerson(manager);
                        break;

                    case 2:
                        manager.ShowAll();
                        break;

                    case 3:
                        CheckLowGPA(manager);
                        break;

                    case 4:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();

        } while (choice != 4);
    }

    // دالة إضافة شخص جديد
    static void AddNewPerson(PersonManager manager)
    {
        Console.WriteLine("\n1. Student");
        Console.WriteLine("2. Teacher");
        Console.WriteLine("3. Staff");
        Console.Write("Choose type: ");

        string type = Console.ReadLine();

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Age: ");
        int age = int.Parse(Console.ReadLine());

        if (!Validator.IsValidName(name) || !Validator.IsValidAge(age))
        {
            Console.WriteLine("Invalid data.");
            return;
        }

        if (type == "1")
        {
            Console.Write("Enter GPA: ");
            double gpa = double.Parse(Console.ReadLine());

            Console.Write("Enter Level: ");
            string level = Console.ReadLine();

            manager.AddPerson(new Student(name, age, gpa, level));
        }
        else if (type == "2")
        {
            Console.Write("Enter Subject: ");
            string subject = Console.ReadLine();

            Console.Write("Enter Experience Years: ");
            int years = int.Parse(Console.ReadLine());

            manager.AddPerson(new Teacher(name, age, subject, years));
        }
        else if (type == "3")
        {
            Console.Write("Enter Department: ");
            string dep = Console.ReadLine();

            manager.AddPerson(new Staff(name, age, dep));
        }
        else
        {
            Console.WriteLine("Invalid type.");
        }
    }

    // دالة فحص الطلاب تبع المعدل المنخفض
    static void CheckLowGPA(PersonManager manager)
    {
        StudentMonitor monitor = new StudentMonitor();

        monitor.OnLowGPA += (Student s) =>
        {
            Console.WriteLine($"Warning: Student {s.Name} has low GPA ({s.GPA})");
        };

        monitor.CheckStudents(manager.GetAll());
    }
}
