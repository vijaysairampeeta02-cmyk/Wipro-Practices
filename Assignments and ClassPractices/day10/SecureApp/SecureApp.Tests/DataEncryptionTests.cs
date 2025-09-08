using NUnit.Framework;

namespace SecureApp.Tests
{
    [TestFixture]
    public class DataEncryptionTests
    {
        [Test]
        public void DataEncryption_EncryptAndDecrypt_MatchesOriginal()
        {
            DataEncryption dataEncryption = new DataEncryption();
            string originalData = "Sensitive Data";

            byte[] encryptedData = dataEncryption.Encrypt(originalData);
            string decryptedData = dataEncryption.Decrypt(encryptedData);

            Assert.AreEqual(originalData, decryptedData);
        }
    }
}
