using System;

class Program
{
    static void Main(string[] args)
    {
        Logger logger = new Logger();
        User user = new User();
        DataEncryption dataEncryption = new DataEncryption();

        try
        {
            user.Register("testUser", "password123");
            logger.LogInfo("User registered successfully.");

            if (user.Authenticate("password123"))
            {
                logger.LogInfo("User authenticated successfully.");
                string sensitiveData = "This is sensitive information.";
                byte[] encryptedData = dataEncryption.Encrypt(sensitiveData);
                logger.LogInfo("Data encrypted successfully.");

                string decryptedData = dataEncryption.Decrypt(encryptedData);
                logger.LogInfo($"Data decrypted successfully. Original: {sensitiveData}, Decrypted: {decryptedData}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
        }
    }
}
