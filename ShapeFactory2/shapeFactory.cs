using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeFactory
{
    public class shapeFactory
    {
        public shapeFactory() { }

        public IShape CreateShape(string type)
        {
            switch (type)
            {
                case "Square":
                    return new Square(4);

                case "Rectangle":
                    return new Rectangle(5,10);

                case "Circle":
                    return new Circle(5);
            }
            throw new ArgumentException();
        }
    }
}
