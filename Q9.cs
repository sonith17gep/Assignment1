using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    abstract class Employee
    {
        public int EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Department { get; set; }
        public int Salary { get; set; }
        public Employee(int employeeId, string? employeeName, string? address,string? city, string? department, int salary)
        {
            EmployeeId = employeeId;
            Name = employeeName;
            Address = address;
            City = city;
            Department = department;
            Salary = salary;
        }
        public abstract int GetSalary();
    }

    class ContractEmployee : Employee
    {
        public int Perks;
        public ContractEmployee(int employeeId, string? employeeName, string? address,string? city, string? department, int salary, int perks): base(employeeId, employeeName, address, city, department, salary)
        {
            Perks = perks;
        }

        public override int GetSalary()
        {
            return Salary + Perks;
        }
    }

    class PermanentEmployee : Employee
    {
        public int ProvidentFund;
        public int NoOfLeaves;
        public PermanentEmployee(int employeeId, string? name, string? address,string? city, string? department, int salary,
                             int noOfLeaves, int providentFund)
        : base(employeeId, name, address, city, department, salary)
        {
            NoOfLeaves = noOfLeaves;
            ProvidentFund = providentFund;
        }

        public override int GetSalary()
        {
            return Salary - ProvidentFund;
        }
    }
    internal class Q9
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select Employee Type:");
            Console.WriteLine("1. Contract Employee");
            Console.WriteLine("2. Permanent Employee");
            Console.WriteLine("Enter choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Name: ");
            string? name = Console.ReadLine();
            Console.WriteLine("Address: ");
            string? address = Console.ReadLine();
            Console.WriteLine("City: ");
            string? city = Console.ReadLine();
            Console.WriteLine("Department: ");
            string? dept = Console.ReadLine();
            Console.WriteLine("Salary: ");
            int salary = Convert.ToInt32(Console.ReadLine());
            Employee? employee = null;

            if (choice == 1)
            {
                Console.WriteLine("Perks: ");
                int perks = Convert.ToInt32(Console.ReadLine());
                employee = new ContractEmployee(id, name, address, city, dept, salary, perks);
            }
            else if (choice == 2)
            {
                Console.WriteLine("No of Leaves: ");
                int leaves = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Provident Fund: ");
                int pf = Convert.ToInt32(Console.ReadLine());
                employee = new PermanentEmployee(id, name, address, city, dept, salary, leaves, pf);
            }
            else
            {
                Console.WriteLine("Invalid Choice");
                return;
            }

            Console.WriteLine("\nEmployee Details:");
            Console.WriteLine($"Name      : {employee.Name}");
            Console.WriteLine($"Department: {employee.Department}");
            Console.WriteLine($"Final Salary: {employee.GetSalary()}");
        }
    }

}
