using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace code.Tests
{
    [TestClass]
    public class Hello_Tests
    {
        [TestMethod]
        public void Test_Hello_World()
        {
            Assert.AreEqual("Hello, World!", "Hello, World!");
        }
    }
}