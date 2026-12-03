using ClassExampleController;
using ClassExampleController.Abstractions;
using ClassExampleModels;
using ClassExampleModels.Enums;
using Moq;

namespace ClassExampleControllerTest
{
    /// <summary>
    /// Test for <see cref="LoginController"/>.
    /// </summary>
    [TestClass]
    public class LoginControllerTest
    {
        /// <summary>
        /// Logins the should be successfull.
        /// </summary>
        [TestMethod]
        public void LoginShouldBeSuccessfull()
        {
            // Arrange
            var username = "testuser";
            var password = "1234";

            var mockDataHandler = new Mock<IDataHandler<User>>();
            mockDataHandler.Setup(x => x.LoadData(Configuration.UsersFilePath)).Returns(
                new List<User>
                {
                    new User
                    (
                        "id",
                        "name",
                        "lastname",
                        "email",
                        "+506 88888888",
                        "username",
                        "password",
                        new DateTime(1990, 1, 1).ToShortDateString(),
                        "1, 2, 3",
                        "0"
                    ),
                    new User
                    (
                        "id",
                        "name",
                        "lastname",
                        "email",
                        "+506 88888888",
                        username,
                        password,
                        new DateTime(1990, 1, 1).ToShortDateString(),
                        "1, 2, 3",
                        "0"
                    )
                });

            var informationService = new InformationService(mockDataHandler.Object);
            var loginController = new LoginController(informationService);

            // Act 
            var result = loginController.Login(username, password);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(username, informationService.CurrentUser?.Username);
            Assert.AreEqual(Role.Admin, informationService.CurrentUser?.Role);
        }

        /// <summary>
        /// Logins the should fail with wrong password.
        /// </summary>
        [TestMethod]
        public void LoginShouldFailWithWrongPassword()
        {
            // Arrange
            var username = "testuser";
            var password = "1";

            var mockDataHandler = new Mock<IDataHandler<User>>();
            mockDataHandler.Setup(x => x.LoadData(It.IsAny<string>())).Returns(
                new List<User>
                {
                    new User
                    (
                        "id",
                        "name",
                        "lastname",
                        "email",
                        "+506 88888888",
                        username,
                        "password",
                        new DateTime(1990, 1, 1).ToShortDateString(),
                        "1, 2, 3",
                        "0"
                    )
                });

            var informationService = new InformationService(mockDataHandler.Object);
            var loginController = new LoginController(informationService);

            // Act 
            var result = loginController.Login(username, password);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(informationService.CurrentUser);
        }
    }
}
