using System;
using System.Collections.Generic;
using System.Text;

namespace SmartEdu_System.Models
{
    public abstract class Person
    {
        private string _fullName = string.Empty;
        private string _email = string.Empty;

        public int ID { get; }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if(!string.IsNullOrEmpty(value))
                    _fullName = value;
                else
                    Console.WriteLine("Full name cannot be empty or whitespace.");
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (value != string.Empty && value.Contains('@'))
                    _email = value;
                else
                    Console.WriteLine("Invalid email address. Must contain '@'.");
            }
        }

        protected Person(int id,string fullName,string email)
        {
            if (id > 0)
                ID = id;
            else
                Console.WriteLine("ID must be a positive integer.");

            FullName = fullName;
            Email = email;
        }

        public abstract string GetRoleDescription();

        public virtual void DisplayProfile()
        {
            Console.WriteLine($"ID: {ID}  |  Name: {FullName}  |  Email: {Email}");
        }
    }
}
