using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lab3;

namespace UnitTestProject1
{

    [TestClass]
    public class TransportTests
    {

        [TestMethod]
        public void Transport_Success()
        {
            Transport transport = new Transport(2);
            Assert.AreEqual(2, transport.NumberOfSeats);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void Transport_InvalidSeats(int value)
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Transport(value));
        }

        [TestMethod]
        public void Transport_Print()
        {
            var transport = new Transport(5);
            Assert.AreEqual("5", transport.Print());
        }
    }



    [TestClass]
    public class BicycleTests
    {
        [TestMethod]
        public void Bicycle_Success()
        {
            Bicycle bic = new Bicycle("велосипед", 2);
            Assert.AreEqual("велосипед", bic.Type);
            Assert.AreEqual(2, bic.NumberOfSeats);
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow(null)]
        public void Bicycle_Invalid_Type(string value)
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Bicycle(value, 2));
        }

        [TestMethod]
        public void Bicycle_Print()
        {
            Bicycle bicycle = new Bicycle("BMX", 1);
            Assert.AreEqual("1 BMX", bicycle.Print());
        }
    }

    [TestClass]
    public class AutoTests
    {
        [TestMethod]
        public void Auto_Success()
        {
            Auto auto = new Auto(101.2, 4);
            Assert.AreEqual(101.2, auto.EnginePower);
            Assert.AreEqual(4, auto.NumberOfSeats);
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(0)]
        public void Auto_Invalid_Engine(double value)
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Auto(value, 2));
        }

        [TestMethod]
        public void Auto_Print()
        {
            Auto auto = new Auto(110, 4);
            Assert.AreEqual("110 4", auto.Print());
        }
    }

    [TestClass]
    public class LightAutoTests
    {
        [TestMethod]
        public void LightAuto_Success()
        {
            LightAuto lauto = new LightAuto("kia spectra", 101.2, 4);
            Assert.AreEqual("kia spectra", lauto.Model);
            Assert.AreEqual(101.2, lauto.EnginePower);
            Assert.AreEqual(4, lauto.NumberOfSeats);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow(null)]
        public void LightAuto_Invalid_Engine(string value)
        {
            Assert.ThrowsException<ArgumentException>(() => new LightAuto(value, 110, 2));
        }

        [TestMethod]
        public void LightAuto_Print()
        {
            LightAuto lauto = new LightAuto("tesla", 110, 4);
            Assert.AreEqual("tesla 110 4", lauto.Print());
        }
    }
}