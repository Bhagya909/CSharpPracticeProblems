using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp
{
    class Student
    {
        public string Name { get; set; }      // non-nullable
        public string? Email { get; set; }    // nullable
    }
    internal class NullReferenceAndRecords
    {

        public static void Main(string[] args) 
        { 

            // Null Reference example
            Student s1 = new Student
            {
                Name = "Bhagya",
                Email = null   // allowed
            };

            Console.WriteLine("Name: " + s1.Name);

            if (s1.Email != null)
            {
                Console.WriteLine(s1.Email);
            }
            else
            {
                Console.WriteLine("email not provided");
            }

            // Using ?? (null-coalescing operator)
            string emailToDisplay = s1.Email ?? "No Email Provided";

            Console.WriteLine("Name: " + s1.Name);
            Console.WriteLine("Email: " + emailToDisplay);



        }
    
    }
}
