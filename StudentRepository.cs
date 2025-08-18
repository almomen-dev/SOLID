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

    // 2. Handles reporting
    public class StudentReport
    {
        public void PrintReport(string name)
        {
            Console.WriteLine($"Printing report for {name}");
        }
    }

    // 3. Handles notifications
    public class EmailService
    {
        public void SendEmail(string email, string message)
        {
            Console.WriteLine($"Email sent to {email}: {message}");
        }
    }


}
