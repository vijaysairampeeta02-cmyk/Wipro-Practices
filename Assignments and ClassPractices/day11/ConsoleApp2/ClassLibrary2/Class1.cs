using ConsoleApp3;
using MSTest.Framework;

namespace ClassLibrary2
{
    [TestFixture]
    public class CalculatorTest
    {
        [Test]
        public void shouldAdd()
        {
            var c = new Calculator();
            var result = c.Add(3, 2);
            Assert.That(result, Is.EqualTo(5));

        }

        [Test]
        public void shouldsub()
        {
            var c = new Calculator();
            var result = c.Sub(3, 2);
            Assert.That(result, Is.EqualTo(1));
        }
    }
}
