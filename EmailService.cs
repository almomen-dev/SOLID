using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Practice
{
    // 3. Handles notifications

    public class EmailService
    {
        public void SendEmail(string email, string message)
        {
            Console.WriteLine($"Email sent to {email}: {message}");
        }
    }
}
