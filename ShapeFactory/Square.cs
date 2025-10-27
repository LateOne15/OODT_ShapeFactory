using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeFactory
{
    public class Square : IShape
    {
        int sidelength;
        
        public Square(int sidelength)
        {
            this.sidelength = sidelength;
        }

        public double CalculateArea()
        {
            return sidelength * sidelength;
        }
    }
}
