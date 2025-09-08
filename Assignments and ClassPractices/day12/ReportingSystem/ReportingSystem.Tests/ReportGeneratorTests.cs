using NUnit.Framework;
using ReportingSystem.Services; // Ensure this matches your actual namespace

namespace ReportingSystem.Tests
{
    [TestFixture]
    public class ReportGeneratorTests
    {
        [Test]
        public void GenerateReport_ShouldReturnReportContent()
        {
            // Arrange
            var reportGenerator = new ReportGenerator();

            // Act
            var result = reportGenerator.GenerateReport();

            // Assert
            Assert.AreEqual("Report Content", result);
        }
    }
}
