using ConsoleApp1;
using Microsoft.VisualStudio.TestTools.UnitTesting;


namespace ClassLibrary1
{
    [TestClass]
    public class CalculatorTest
    {
        [TestMethod]
        public void shouldAdd()
        {
            var c = new Calculator();
            var result = c.Add(3, 2);
            Assert.That(result, Is.EqualTo(5));

        }

        [TestMethod]
        public void shouldsub()
        {
            var c = new Calculator();
            var result = c.Sub(3, 2);
            Assert.That(result, Is.EqualTo(1));
        }
    }
}
