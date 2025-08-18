using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Practice
{
   public class Rectangle: shape
    {
        public double Height {  get; set; }
        public double Width { get; set; }
        public Rectangle(double height, double width) 
        { 
            Height = height;
            Width= width; 
        }

        public override double CalculateArea()
        {
            return Height*Width; 
        }

    }
}
