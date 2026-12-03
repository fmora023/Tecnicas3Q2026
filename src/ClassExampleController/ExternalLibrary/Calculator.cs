
namespace ClassExampleController.ExternalLibrary
{
    /// <summary>
    /// A calculator for testing purpose.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Adds the specified item1.
        /// </summary>
        /// <param name="item1">The item1.</param>
        /// <param name="item2">The item2.</param>
        /// <returns>the sum of item1 and item2</returns>
        public int Add(int item1, int item2)
        {
            return item1 + item2;
        }

        /// <summary>
        /// Divs the specified item1.
        /// </summary>
        /// <param name="item1">The item1.</param>
        /// <param name="item2">The item2.</param>
        /// <returns>The result of dividing item1 by item2.</returns>
        public double Div(int item1, int item2)
        {
            if (item2 == 0)
            {
                throw new DivideByZeroException("item1 cannot be zero.");
            }

            return (double)item1 / item2;
        }
    }
}
