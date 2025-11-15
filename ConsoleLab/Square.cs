using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleLab
{
    public class Square : IShape
    {
        public double Side { get; set; }
        public Square(double side)
        {
            Side = side;
        }
        public double GetArea()
        {
            return Side * Side;
        }
        public double GetPerimetr()
        {
            return 4 * Side;
        }
    }
}
