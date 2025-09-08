using Moq; // Ensure Moq is installed
using NUnit.Framework;

using ReportingSystem.Services; // Ensure this matches your actual namespace

namespace ReportingSystem.Tests
{
    [TestFixture]
    public class ReportServiceTests
    {
        [Test]
        public void CreateAndSaveReport_ShouldCallFormatterAndSaver()
        {
            // Arrange
            var mockFormatter = new Mock<IReportFormatter>();
            mockFormatter.Setup(f => f.Format(It.IsAny<string>())).Returns("Formatted Report");
            var mockSaver = new Mock<IReportSaver>(); // Assuming you have an IReportSaver interface
            var reportService = new ReportService(mockFormatter.Object, mockSaver.Object);

            // Act
            reportService.CreateAndSaveReport();

            // Assert
            mockFormatter.Verify(f => f.Format(It.IsAny<string>()), Times.Once);
            mockSaver.Verify(s => s.Save(It.IsAny<string>()), Times.Once); // Assuming Save method exists
        }
    }
}
