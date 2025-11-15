using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLab
{
    public class Rectangle:IShape
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public Rectangle(double length, double width)
        {
            Length= length;
            Width= width;
        }
        public double GetArea()
        {
            return Length*Width;
        }
        public double GetPerimetr()
        {
            return (Length+Width)*2;
        }
    }
}
