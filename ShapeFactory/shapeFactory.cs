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
                case "square":
                    return new Square(4);

                case "rectangle":
                    return new Rectangle(5,10);

                case "circle":
                    return new Circle(5);
            }
            throw new ArgumentException();
        }
    }
}
