using ClassExampleController.ExternalLibrary;
using System.Diagnostics.Contracts;

namespace ClassExampleControllerTest.ExternalLibrary
{
    /// <summary>
    /// Test for <see cref="Calculator"/>.
    /// </summary>
    [TestClass]
    public class CalculatorTest
    {
        /// <summary>
        /// Tests the addition.
        /// </summary>
        [TestMethod]
        public void TestAddition()
        {
            // AAA arrange, act, assert
            // BDD given, when, then
            // Arrange
            var item1 = 8;
            var item2 = 10;
            var calculator = new Calculator();

            // Act
            var result = calculator.Add(item1, item2);

            // Assert
            Assert.AreEqual(18, result);
        }

        /// <summary>
        /// Tests the div with valid range.
        /// </summary>
        [TestMethod]
        public void TestDivWithValidRange()
        {
            // Arrange
            var item1 = 5;
            var item2 = 7;
            var calculator = new Calculator();

            // Act
            var result = calculator.Div(item1, item2);

            // Assert
            Assert.AreEqual(0.7142857142857143, result);
        }

        /// <summary>
        /// Tests the division by zero should throw exception.
        /// </summary>
        [TestMethod]
        public void DivisioByZeroShoulThrowEx()
        {
            // Arrange
            var item1 = 8;
            var item2 = 0;
            var calculator = new Calculator();

            // Act and Assert
            Assert.ThrowsException<DivideByZeroException>(() => calculator.Div(item1, item2));
        }

        /// <summary>
        /// Tests the division by zero should throw exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void DivisioByZeroShoulThrowEx2()
        {
            // Arrange
            var item1 = 8;
            var item2 = 0;
            var calculator = new Calculator();

            // Act and Assert
            var result = calculator.Div(item1, item2);
        }
    }
}
