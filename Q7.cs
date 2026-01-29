using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

namespace Assignment1
{
    class Candidate
    {
        public string Name {  get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public char Gender { get; set; }

        public Candidate(string name, DateTime birthDate, string email,string contact, char gender)
        {
            Name = name;
            BirthDate = birthDate;
            Email = email;
            Contact = contact;
            Gender = gender;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Name {Name} Birthdate {BirthDate} Email {Email} Contact {Contact} Gender {Gender}  ");
        }
    }

    class Manager
    {
        public List<Candidate> candidates;

        public Manager()
        {
            candidates = new List<Candidate>()
            {
                new Candidate(
                    "John Doe",
                    new DateTime(1995, 5, 12),
                    "john.doe@email.com",
                    "9876543210",
                    'M'
                ),
                 new Candidate(
                    "John",
                    new DateTime(1990, 12, 12),
                    "john.doe@email.com",
                    "9876543277",
                    'F'
                ),
                new Candidate(
                    "Jane Smith",
                    new DateTime(1998, 8, 25),
                    "jane.smith@email.com",
                    "9123456780",
                    'F'
                ),
                new Candidate(
                    "Jane Smith",
                    new DateTime(1998, 3, 25),
                    "jane.smith@email.com",
                    "9123457802",
                    '<'
                ),
                new Candidate(
                    "Alex Brown",
                    new DateTime(1993, 2, 10),
                    "alex.brown@email.com",
                    "9988776655",
                    'M'
                )
            };
        }

        public void March()
        {
           List<Candidate> results = candidates.Where(c => c.BirthDate.Month == 3).ToList();
            Console.WriteLine("Candidate born in March");
            foreach(var c in results)
            {
                Console.WriteLine($"Name {c.Name} Birthdate {c.BirthDate} Email {c.Email} Contact {c.Contact} Gender {c.Gender} ");
            }
            Console.WriteLine();
        }

        public void December()
        {
            List<Candidate> results = candidates.Where(c => c.BirthDate.Month == 12).ToList();
            Console.WriteLine("Candidates born in December "+  results.Count);
            Console.WriteLine();
        }
        public void Female()
        {
            List<Candidate> results = candidates.Where(c => c.Gender=='F').ToList();
            Console.WriteLine("Candidate Females");
            foreach (var c in results)
            {
                Console.WriteLine($"Name {c.Name} Birthdate {c.BirthDate} Email {c.Email} Contact {c.Contact} Gender {c.Gender} ");
            }
            Console.WriteLine();
        }
        public void BornBefore1997()
        {
            List<Candidate> results = candidates.Where(c => c.BirthDate.Year < 1997).ToList();
            Console.WriteLine("Candidate born before 1997");
            foreach (var c in results)
            {
                Console.WriteLine($"Name {c.Name} Birthdate {c.BirthDate} Email {c.Email} Contact {c.Contact} Gender {c.Gender} ");
            }
            Console.WriteLine();

        }

    }

    internal class Q7
    {
        static void Main(string[] args)
        {
            Manager manager = new Manager();
            manager.Female();
            manager.BornBefore1997();
            manager.March();
            manager.December();

        }
    }
}
