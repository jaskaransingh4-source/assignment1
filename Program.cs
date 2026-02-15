// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


using System;
using System.Collections.Generic;

namespace StudentEmployeeManagement
{
    class Program
    {
        static List<Student> students = new List<Student>();
        static List<Employee> employees = new List<Employee>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine(" STUDENT & EMPLOYEE MANAGEMENT SYSTEM");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Manage Students");
                Console.WriteLine("2. Manage Employees");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        StudentMenu();
                        break;
                    case 2:
                        EmployeeMenu();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        // ================= STUDENT MENU =================
        static void StudentMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("------ STUDENT MANAGEMENT ------");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("0. Back");
                Console.Write("Enter choice: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        ViewStudents();
                        break;
                    case 3:
                        UpdateStudent();
                        break;
                    case 4:
                        DeleteStudent();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        // ================= EMPLOYEE MENU =================
        static void EmployeeMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("------ EMPLOYEE MANAGEMENT ------");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View Employees");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("0. Back");
                Console.Write("Enter choice: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ViewEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        DeleteEmployee();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }
            }
        }

        // ================= STUDENT CRUD =================
        static void AddStudent()
        {
            Console.Clear();
            Console.WriteLine("Add Student");

            Console.Write("Name: ");
            string name = ReadNonEmptyString();

            Console.Write("Age: ");
            int age = ReadIntInRange(5, 100);

            students.Add(new Student { Id = students.Count + 1, Name = name, Age = age });

            Console.WriteLine("Student added successfully!");
            Pause();
        }

        static void ViewStudents()
        {
            Console.Clear();
            Console.WriteLine("Student List");

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                foreach (var s in students)
                {
                    Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Age: {s.Age}");
                }
            }
            Pause();
        }

        static void UpdateStudent()
        {
            Console.Clear();
            Console.Write("Enter Student ID to update: ");
            int id = ReadInt();

            var student = students.Find(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found!");
            }
            else
            {
                Console.Write("New Name: ");
                student.Name = ReadNonEmptyString();

                Console.Write("New Age: ");
                student.Age = ReadIntInRange(5, 100);

                Console.WriteLine("Student updated!");
            }
            Pause();
        }

        static void DeleteStudent()
        {
            Console.Clear();
            Console.Write("Enter Student ID to delete: ");
            int id = ReadInt();

            var student = students.Find(s => s.Id == id);
            if (student == null)
            {
                Console.WriteLine("Student not found!");
            }
            else
            {
                students.Remove(student);
                Console.WriteLine("Student deleted!");
            }
            Pause();
        }

        // ================= EMPLOYEE CRUD =================
        static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("Add Employee");

            Console.Write("Name: ");
            string name = ReadNonEmptyString();

            Console.Write("Salary: ");
            double salary = ReadDouble();

            employees.Add(new Employee { Id = employees.Count + 1, Name = name, Salary = salary });

            Console.WriteLine("Employee added successfully!");
            Pause();
        }

        static void ViewEmployees()
        {
            Console.Clear();
            Console.WriteLine("Employee List");

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
            }
            else
            {
                foreach (var e in employees)
                {
                    Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, Salary: {e.Salary}");
                }
            }
            Pause();
        }

        static void UpdateEmployee()
        {
            Console.Clear();
            Console.Write("Enter Employee ID to update: ");
            int id = ReadInt();

            var employee = employees.Find(e => e.Id == id);
            if (employee == null)
            {
                Console.WriteLine("Employee not found!");
            }
            else
            {
                Console.Write("New Name: ");
                employee.Name = ReadNonEmptyString();

                Console.Write("New Salary: ");
                employee.Salary = ReadDouble();

                Console.WriteLine("Employee updated!");
            }
            Pause();
        }

        static void DeleteEmployee()
        {
            Console.Clear();
            Console.Write("Enter Employee ID to delete: ");
            int id = ReadInt();

            var employee = employees.Find(e => e.Id == id);
            if (employee == null)
            {
                Console.WriteLine("Employee not found!");
            }
            else
            {
                employees.Remove(employee);
                Console.WriteLine("Employee deleted!");
            }
            Pause();
        }

        // ================= HELPERS =================
        static int ReadInt()
        {
            while (true)
            {
                try
                {
                    return int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.Write("Invalid number. Try again: ");
                }
            }
        }

        static int ReadIntInRange(int min, int max)
        {
            while (true)
            {
                int value = ReadInt();
                if (value >= min && value <= max)
                    return value;

                Console.Write($"Enter value between {min} and {max}: ");
            }
        }

        static double ReadDouble()
        {
            while (true)
            {
                try
                {
                    return double.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.Write("Invalid number. Try again: ");
                }
            }
        }

        static string ReadNonEmptyString()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.Write("Input cannot be empty. Try again: ");
            }
        }

        static void Pause()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    class Student
    {
        public int Id;
        public string Name;
        public int Age;
    }

    class Employee
    {
        public int Id;
        public string Name;
        public double Salary;
    }
}


