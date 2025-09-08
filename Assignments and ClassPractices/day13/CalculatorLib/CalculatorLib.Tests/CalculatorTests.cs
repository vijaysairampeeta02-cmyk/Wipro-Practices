using NUnit.Framework;
using CalculatorLib;
using System;

namespace CalculatorLib.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        private Calculator calculator;

        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [Test]
        public void Add_ValidInputs_ReturnsCorrectResult()
        {
            double result = calculator.Add(3, 5);
            Assert.AreEqual(8, result);
        }

        [Test]
        public void Subtract_ValidInputs_ReturnsCorrectResult()
        {
            double result = calculator.Subtract(10, 4);
            Assert.AreEqual(6, result);
        }

        [Test]
        public void Multiply_ValidInputs_ReturnsCorrectResult()
        {
            double result = calculator.Multiply(4, 2.5);
            Assert.AreEqual(10, result);
        }

        [Test]
        public void Divide_ValidInputs_ReturnsCorrectResult()
        {
            double result = calculator.Divide(20, 4);
            Assert.AreEqual(5, result);
        }
               
    }
}
