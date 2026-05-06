using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lab1;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        
        [TestMethod]
        public void TestArea()
        {
            // Арранж
            Figure result;
            FigureFunctions.Create(4, out result);

            // Акт
            double area = FigureFunctions.Area(result);

            // Ассерт
            double expectedArea = 518.955;
            Assert.AreEqual(expectedArea, area, 1e-3);
        }
        [TestMethod]
        public void TestVolume()
        {
            // Арранж
            Figure result;
            FigureFunctions.Create(4, out result);

            // Акт
            double vol = FigureFunctions.Volume(result);

            // Ассерт
            double expectedVolume = 870.378;
            Assert.AreEqual(expectedVolume, vol, 1e-3);
        }

        [TestMethod]
        [DataRow(0, true, null)]  
        [DataRow(-5, true, null)]
        [DataRow(18, false, "18")]
        [DataRow(25, false, "25")]
        public void TestFigure_WithDataRow(int value, bool shouldThrow, string expected)
        {
            Figure result;

            if (shouldThrow)
            {
                Assert.ThrowsException<ArgumentException>(() =>
                    FigureFunctions.Create(value, out result));
            }
            else
            {
                FigureFunctions.Create(value, out result);
                string res = FigureFunctions.Print(result);
                Assert.AreEqual(expected, res);
            }
        }
    }
}
