using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    class User
    {
        public string? UserName {  get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }

        public User(string? Username,string? Password,string? Role)
        {
            this.UserName = Username;
            this.Password = Password;
            this.Role = Role;
        }
    }
    class Security
    {
        public List<User> users { get; set; }
        public Security()
        {
            users = new List<User>()
            {
                new User("SS","aa","manager"),
                new User("sa","asd","admin"),
                new User("ra","raa","user"),
                new User("ko","kow","admin"),
                new User("so","soo","user")
            };
        }
        public bool ValidateUser(User user)
        {
            return user != null && users.Any(u =>
            {
                return u.UserName == user.UserName && u.Password == user.Password && u.Role == user.Role; 
            });
        }
    }
    internal class Q5
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Username");
            string userName = Console.ReadLine();
            Console.WriteLine("Enter Password");
            string password = Console.ReadLine();
            Console.WriteLine("Enter Role");
            string role = Console.ReadLine();
            Security security = new Security();
            bool logged = security.ValidateUser(new User(userName,password,role));
            if (logged)
            {
                Console.WriteLine("Login Sucess");
            }
            else
            {
                Console.WriteLine("Login failed");
            }
        }
    }
}
