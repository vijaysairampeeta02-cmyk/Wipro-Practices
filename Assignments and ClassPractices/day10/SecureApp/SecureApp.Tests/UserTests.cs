using NUnit.Framework;

namespace SecureApp.Tests
{
    [TestFixture]
    public class UserTests
    {
        [Test]
        public void User_RegistrationAndAuthentication_Success()
        {
            User user = new User();
            user.Register("testUser", "password123");

            Assert.IsTrue(user.Authenticate("password123"));
            Assert.IsFalse(user.Authenticate("wrongPassword"));
        }
    }
}
