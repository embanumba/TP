using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Lab6;

namespace UnitTestProject6
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_Name_Success()
        {
            GameCharacter hero = new GameCharacter();
            hero.SetName("Таурен");
            Boss boss = new Boss();
            boss.SetName("Азшара");
            Assert.AreEqual("Таурен", hero.Print());
            Assert.AreEqual("Азшара", boss.Print());
        }

        
    }
}
