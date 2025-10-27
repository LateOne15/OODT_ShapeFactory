using ShapeFactory;

namespace ShapeFactoryTestDriven
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CreateCircle_ShouldReturnCircleObject()
        {
            // Arrange
            var factory = new shapeFactory();

            // Act
            var shape = factory.CreateShape("Circle");

            // Assert
            Assert.IsInstanceOf<Circle>(shape);
        }

        [Test]
        public void CreateRectangle_ShouldReturnRectangleObject()
        {
            // Arrange
            var factory = new shapeFactory();

            // Act
            var shape = factory.CreateShape("Rectangle");

            // Assert
            Assert.IsInstanceOf<Rectangle>(shape);
        }

        [Test]
        public void CreateSquare_ShouldReturnSquareObject()
        {
            // Arrange
            var factory = new shapeFactory();

            // Act
            var shape = factory.CreateShape("Square");

            // Assert
            Assert.IsInstanceOf<Square>(shape);
        }

        [Test]
        public void CreateUnknownShape_ShouldThrowException()
        {
            // Arrange
            var factory = new shapeFactory();

            // Act & Assert
            Assert.Throws<System.ArgumentException>(() => factory.CreateShape("Triangle"));
        }

        [Test]
        public void Circle_ShouldHaveArea()
        {
            // Arrange
            var shape = new Circle(5);

            // Act
            var area = shape.CalculateArea();

            // Assert
            Assert.AreEqual(78.54, area, 0.01); // π * r² where r = 5
        }

        [Test]
        public void Rectangle_ShouldHaveArea()
        {
            // Arrange
            var shape = new Rectangle(5, 10);

            // Act
            var area = shape.CalculateArea();

            // Assert
            Assert.AreEqual(50, area);
        }

        [Test]
        public void Square_ShouldHaveArea()
        {
            // Arrange
            var shape = new Square(4);

            // Act
            var area = shape.CalculateArea();

            // Assert
            Assert.AreEqual(16, area);
        }
    }
}