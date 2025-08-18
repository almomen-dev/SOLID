using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Practice
{
    // 2. Handles reporting

    public class StudentReport
    {
        public void PrintReport(string name)
        {
            Console.WriteLine($"Printing report for {name}");
        }
    }
}
