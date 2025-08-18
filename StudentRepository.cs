using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Practice
{
    // 1. Handles database operations
    public class StudentRepository
    {
        public void AddStudent(string name)
        {
            Console.WriteLine($"{name} added to database.");
        }
    }

}
