using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lab2;
//переделано

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest2
    {
        [TestMethod]
        public void Circle_Success()
        {
            
            Circle circle = new Circle(5, 5, 5.5);
            
            Assert.AreEqual(5, circle.CenterX);
            Assert.AreEqual(5, circle.CenterY);
            Assert.AreEqual(5.5, circle.Radius);
        }

        [DataTestMethod]
        [DataRow(5, 5, 0)]
        [DataRow(5, 5, -1)]
        public void InvalidRadius(double x, double y, double radius)
        {
            Assert.ThrowsException<ArgumentException>(() => new Circle(x, y, radius));
        }


        [TestMethod]
        public void Circle_FromString_Success()
        {
            // Arrange
            string input = "15 35 7,5";

            // Act
            var circle = new Circle(input);

            // Assert
            Assert.AreEqual(15, circle.CenterX);
            Assert.AreEqual(35, circle.CenterY);
            Assert.AreEqual(7.5, circle.Radius);
        }

        [TestMethod]
        public void SetFromString_Success()
        {
            // Arrange
            Circle circle = new Circle("15 35 5");

            // Assert
            Assert.AreEqual(15, circle.CenterX);
            Assert.AreEqual(35, circle.CenterY);
            Assert.AreEqual(5, circle.Radius);
        }

        [DataTestMethod]
        [DataRow("10 20")]
        [DataRow("0 0 -5")]
        public void FromString_Inavlid (string value)
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Circle(value));
        }

        [TestMethod]
        public void MoveCenter_Success()
        {
            // Arrange
            var circle = new Circle(0, 0, 5);

            // Act
            circle.MoveCenter(42, 84);

            // Assert
            Assert.AreEqual(42, circle.CenterX);
            Assert.AreEqual(84, circle.CenterY);
            Assert.AreEqual(5, circle.Radius);
        }
    }
}
