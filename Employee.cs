using System;
using System.Collections.Generic;

namespace EmployeePayrollSystem
{
    class Employee
    {
        public int Id;
        public string Name;
        public double BasicPay;
        public double HRA;
        public double DA;
        public double Tax;

        public double CalculateGrossSalary()
        {
            return BasicPay + HRA + DA;
        }

        public double CalculateNetSalary()
        {
            return CalculateGrossSalary() - Tax;
        }

        public void DisplayPayslip()
        {
            Console.WriteLine("\n----- Payslip -----");
            Console.WriteLine($"Employee ID   : {Id}");
            Console.WriteLine($"Name          : {Name}");
            Console.WriteLine($"Basic Pay     : {BasicPay:C}");
            Console.WriteLine($"HRA           : {HRA:C}");
            Console.WriteLine($"DA            : {DA:C}");
            Console.WriteLine($"Gross Salary  : {CalculateGrossSalary():C}");
            Console.WriteLine($"Tax Deduction : {Tax:C}");
            Console.WriteLine($"Net Salary    : {CalculateNetSalary():C}");
            Console.WriteLine("--------------------\n");
        }
    }

    class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("===== Employee Payroll System =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View All Employees");
                Console.WriteLine("3. Generate Payslip");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                
                if (!int.TryParse(Console.ReadLine(), out choice)) {
                    Console.WriteLine("Invalid input. Try again.\n");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ViewEmployees();
                        break;
                    case 3:
                        GeneratePayslip();
                        break;
                    case 4:
                        Console.WriteLine("Exiting Program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.\n");
                        break;
                }

            } while (choice != 4);
        }

        static void AddEmployee()
        {
            Employee emp = new Employee();

            Console.Write("Enter Employee ID: ");
            emp.Id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            emp.Name = Console.ReadLine();

            Console.Write("Enter Basic Pay: ");
            emp.BasicPay = double.Parse(Console.ReadLine());

            Console.Write("Enter HRA: ");
            emp.HRA = double.Parse(Console.ReadLine());

            Console.Write("Enter DA: ");
            emp.DA = double.Parse(Console.ReadLine());

            Console.Write("Enter Tax: ");
            emp.Tax = double.Parse(Console.ReadLine());

            employees.Add(emp);
            Console.WriteLine("Employee added successfully!\n");
        }

        static void ViewEmployees()
        {
            Console.WriteLine("\n--- Employee List ---");

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees added.\n");
                return;
            }

            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}");
            }

            Console.WriteLine();
        }

        static void GeneratePayslip()
        {
            Console.Write("Enter Employee ID to generate payslip: ");
            int id = int.Parse(Console.ReadLine());

            Employee emp = employees.Find(e => e.Id == id);
            if (emp != null)
            {
                emp.DisplayPayslip();
            }
            else
            {
                Console.WriteLine("Employee not found.\n");
            }
        }
    }
}
