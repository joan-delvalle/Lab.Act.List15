using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> registeredCourses = new List<string>();
                int maxCourses = 6;

                Console.WriteLine("Register up to 6 courses (course codes must be exactly 5 characters long):");

                while (registeredCourses.Count < maxCourses)
                {
                    Console.Write($"\nEnter course code #{registeredCourses.Count + 1}: ");
                    string code = Console.ReadLine().ToUpper();

                    if (code.Length != 5)
                    {
                        Console.WriteLine("❌ Error: Course code must be exactly 5 characters long.");
                        continue;
                    }

                    if (registeredCourses.Contains(code))
                    {
                        Console.WriteLine("Error: Duplicate course code. Try a different one.");
                        continue;
                    }

                    registeredCourses.Add(code);
                    Console.WriteLine("Course registered successfully.");
                }

                // Display all registered courses
                Console.WriteLine("\n Registered Courses");
                foreach (string course in registeredCourses)
                {
                    Console.WriteLine(course);
                }
            
        }

    }
}

