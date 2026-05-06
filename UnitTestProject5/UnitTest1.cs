using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lab5;

namespace UnitTestProject5
{
    [TestClass]
    public class NPC
    {
        [TestMethod]
        public void Name_Test_Success()
        {
            Player npc = new Player("таурен");

            Assert.AreEqual("таурен", npc.Nickname);
        }
        [TestMethod]
        public void Print_Test()
        {
            Player npc = new Player("таурен");

            Assert.AreEqual("таурен 5", npc.Info());
        }
        
        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [ExpectedException(typeof(ArgumentException))]

        public void Test_Invalid_Name(string value)
        {
            Player testObject = new Player(value);
            throw new Exception();
        }
    }
    [TestClass]
    public class NPC_Methods
    {
        [TestMethod]
        [DataRow(6)]
        [DataRow(-1)]
        [ExpectedException(typeof(ArgumentException))]

        public void Test_Invalid_Damage(int value)
        {
            Player npc = new Player("таурен");
            PlayerExtensions.Damage(value);

            throw new Exception();
        }
        [TestMethod]
        public void Test_Damage_Success()
        {
            Player npc = new Player("дреней");
            PlayerExtensions.Damage(2);

            Assert.AreEqual("дреней 3", npc.Info());
        }

    }
}
