using Lab4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;


namespace UnitTestProject4
{
    [TestClass]
    public class PlaceTests
        {
        
            [TestMethod]
            public void Place_Create_Success()
            {
                var place = new TestPlace(5);

                Assert.AreEqual(5, place.Floor);
            }

            [TestMethod]
            public void Place_ToString_Success()
            {
                var place = new TestPlace(7);
                var result = place.ToString();

                Assert.AreEqual("7", result);
            }

            [TestMethod]
            public void Place_Cost_Success()
            {
                var place = new TestPlace(2);
                var cost = place.Cost();

                Assert.AreEqual(0, cost);
            }

        
            [TestMethod]
            public void Place_Create_Zero_Success()
            {
                var place = new TestPlace(0);

                Assert.AreEqual(0, place.Floor);
            }

        [TestMethod]
        public void Place_Create_Minus_Success()
        {
            var place = new TestPlace(-5);

            Assert.AreEqual(-5, place.Floor);
        }
    }
    public class TestPlace : Place
    {
        public TestPlace(int floor) : base(floor) { }
        public override double Cost() => 0;
    }

    [TestClass]
    public class ApartmentTests
    {
        [TestMethod]
        public void Apartment_Create_Success()
        {
            var apartment = new Apartment(3, 2);

            Assert.AreEqual(3, apartment.Floor);
            Assert.AreEqual(2, apartment.Room);
            Assert.AreEqual(23200, apartment.Cost());
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(-5)]
        public void Apartment_Create_InvalidRoom(int invalidRoom)
        {
            Assert.ThrowsException<ArgumentException>(() => new Apartment(2, invalidRoom));
        }

        [TestMethod]
        public void Apartment_SetRoom_WithZero_ThrowsArgumentException()
        {
            var apartment = new Apartment(1, 2);

            Assert.ThrowsException<ArgumentException>(() => apartment.Room = 0);
        }

        [TestMethod]
        public void Apartment_ToString()
        {
            var apartment = new Apartment(5, 3);
            var result = apartment.ToString();

            Assert.AreEqual("5, 3, 34800", result);
        }

        [DataTestMethod]
        [DataRow(1, 11600)]
        [DataRow(2, 23200)]
        [DataRow(4, 46400)]
        public void Apartment_Cost_Calculate(int rooms, double expectedCost)
        {
            var apartment = new Apartment(1, rooms);
            var cost = apartment.Cost();

            Assert.AreEqual(expectedCost, cost);
        }
    }
    //тест что метод кост виртуальнвй + тестирование этажа в наследниках
    /// <summary>
    /// /////////////////////////
    /// </summary>
    [TestClass]
    public class OfficeTests
    {
        [TestMethod]
        public void Office_Create_WithValidData_Success()
        {
            var office = new Office(10, 105.5);

            Assert.AreEqual(10, office.Floor);
            Assert.AreEqual(105.5, office.Area);
            Assert.AreEqual(84400, office.Cost());
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-10)]
        [DataRow(-100.5)]
        public void Office_Create_InvalidArea(double invalidArea)
        {
            Assert.ThrowsException<ArgumentException>(() => new Office(5, invalidArea));
        }

        [TestMethod]
        public void Office_SetArea_WithNegative_ThrowsArgumentException()
        {
            var office = new Office(2, 50);

            Assert.ThrowsException<ArgumentException>(() => office.Area = -25);
        }

        [TestMethod]
        public void Office_ToString()
        {
            var office = new Office(7, 80.25);
            var result = office.ToString();

            Assert.AreEqual("7, 80,25, 64200", result);
        }

        [DataTestMethod]
        [DataRow(50, 40000)]
        [DataRow(100.5, 80400)]
        [DataRow(1, 800)]
        public void Office_Cost_CalculatedCorrectly(double area, double expectedCost)
        {
            var office = new Office(1, area);
            var cost = office.Cost();

            Assert.AreEqual(expectedCost, cost);
        }

        
        [TestMethod]
        public void Office_ToString_VerifyFormat()
        {
            var office = new Office(5, 120.75);
            string result = office.ToString();

            StringAssert.Contains(result, "5");
            StringAssert.Contains(result, "120,75");
            StringAssert.Contains(result, "96600");
        }
    }

}

