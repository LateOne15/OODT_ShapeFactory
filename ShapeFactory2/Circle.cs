using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeFactory
{
    public class Circle : IShape
    {
        int radius;

        public Circle(int radius)
        {
            this.radius = radius;
        }

        public double CalculateArea()
        {
            return radius * radius * Math.PI;
        }
    }
}
