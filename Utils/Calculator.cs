using System;
using System.Collections.Generic;

namespace DocumentationExample.Utils
{
    /// <summary>
    /// Provides basic mathematical calculation operations.
    /// This utility class implements common arithmetic operations with proper error handling.
    /// </summary>
    /// <remarks>
    /// The Calculator class is designed to be stateless and thread-safe.
    /// All methods are static or instance methods that don't maintain internal state.
    /// </remarks>
    /// <example>
    /// <code>
    /// var calculator = new Calculator();
    /// var result = calculator.Add(10, 5); // Returns 15
    /// var average = Calculator.Average(new[] { 1.0, 2.0, 3.0, 4.0, 5.0 }); // Returns 3.0
    /// </code>
    /// </example>
    public class Calculator
    {
        /// <summary>
        /// Adds two integer numbers.
        /// </summary>
        /// <param name="a">The first number to add</param>
        /// <param name="b">The second number to add</param>
        /// <returns>The sum of the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// int result = calculator.Add(10, 5); // Returns 15
        /// int negativeResult = calculator.Add(-10, 5); // Returns -5
        /// </code>
        /// </example>
        public int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Adds two double-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first number to add</param>
        /// <param name="b">The second number to add</param>
        /// <returns>The sum of the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Add(10.5, 5.25); // Returns 15.75
        /// double preciseResult = calculator.Add(0.1, 0.2); // Returns 0.30000000000000004
        /// </code>
        /// </example>
        public double Add(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Subtracts the second number from the first number.
        /// </summary>
        /// <param name="a">The number to subtract from</param>
        /// <param name="b">The number to subtract</param>
        /// <returns>The difference between the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// int result = calculator.Subtract(10, 3); // Returns 7
        /// int negativeResult = calculator.Subtract(5, 10); // Returns -5
        /// </code>
        /// </example>
        public int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Subtracts the second double-precision number from the first.
        /// </summary>
        /// <param name="a">The number to subtract from</param>
        /// <param name="b">The number to subtract</param>
        /// <returns>The difference between the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Subtract(10.5, 3.25); // Returns 7.25
        /// </code>
        /// </example>
        public double Subtract(double a, double b)
        {
            return a - b;
        }

        /// <summary>
        /// Multiplies two integer numbers.
        /// </summary>
        /// <param name="a">The first number to multiply</param>
        /// <param name="b">The second number to multiply</param>
        /// <returns>The product of the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// int result = calculator.Multiply(4, 5); // Returns 20
        /// int zeroResult = calculator.Multiply(10, 0); // Returns 0
        /// </code>
        /// </example>
        public int Multiply(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Multiplies two double-precision floating-point numbers.
        /// </summary>
        /// <param name="a">The first number to multiply</param>
        /// <param name="b">The second number to multiply</param>
        /// <returns>The product of the two numbers</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Multiply(2.5, 4.0); // Returns 10.0
        /// </code>
        /// </example>
        public double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Divides the first number by the second number.
        /// </summary>
        /// <param name="a">The dividend (number to be divided)</param>
        /// <param name="b">The divisor (number to divide by)</param>
        /// <returns>The quotient of the division</returns>
        /// <exception cref="DivideByZeroException">Thrown when the divisor is zero</exception>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Divide(10, 2); // Returns 5.0
        /// 
        /// // Handle division by zero
        /// try
        /// {
        ///     calculator.Divide(10, 0);
        /// }
        /// catch (DivideByZeroException ex)
        /// {
        ///     Console.WriteLine($"Error: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            return (double)a / b;
        }

        /// <summary>
        /// Divides the first double-precision number by the second.
        /// </summary>
        /// <param name="a">The dividend (number to be divided)</param>
        /// <param name="b">The divisor (number to divide by)</param>
        /// <returns>The quotient of the division</returns>
        /// <exception cref="DivideByZeroException">Thrown when the divisor is zero</exception>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Divide(10.5, 2.5); // Returns 4.2
        /// </code>
        /// </example>
        public double Divide(double a, double b)
        {
            if (Math.Abs(b) < double.Epsilon)
                throw new DivideByZeroException("Cannot divide by zero.");

            return a / b;
        }

        /// <summary>
        /// Calculates the power of a number raised to the specified exponent.
        /// </summary>
        /// <param name="baseNumber">The base number</param>
        /// <param name="exponent">The exponent to raise the base to</param>
        /// <returns>The result of baseNumber raised to the power of exponent</returns>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.Power(2, 3); // Returns 8.0 (2^3)
        /// double squareRoot = calculator.Power(9, 0.5); // Returns 3.0 (√9)
        /// double reciprocal = calculator.Power(2, -1); // Returns 0.5 (1/2)
        /// </code>
        /// </example>
        public double Power(double baseNumber, double exponent)
        {
            return Math.Pow(baseNumber, exponent);
        }

        /// <summary>
        /// Calculates the square root of the specified number.
        /// </summary>
        /// <param name="number">The number to calculate the square root of</param>
        /// <returns>The square root of the number</returns>
        /// <exception cref="ArgumentException">Thrown when the number is negative</exception>
        /// <example>
        /// <code>
        /// var calculator = new Calculator();
        /// double result = calculator.SquareRoot(16); // Returns 4.0
        /// double preciseResult = calculator.SquareRoot(2); // Returns 1.4142135623730951
        /// 
        /// // Handle negative numbers
        /// try
        /// {
        ///     calculator.SquareRoot(-4);
        /// }
        /// catch (ArgumentException ex)
        /// {
        ///     Console.WriteLine($"Error: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public double SquareRoot(double number)
        {
            if (number < 0)
                throw new ArgumentException("Cannot calculate square root of negative number.", nameof(number));

            return Math.Sqrt(number);
        }

        /// <summary>
        /// Calculates the average of a collection of double-precision numbers.
        /// This is a static method that can be called without creating an instance.
        /// </summary>
        /// <param name="numbers">The collection of numbers to average</param>
        /// <returns>The arithmetic mean of the numbers</returns>
        /// <exception cref="ArgumentNullException">Thrown when the numbers collection is null</exception>
        /// <exception cref="ArgumentException">Thrown when the numbers collection is empty</exception>
        /// <example>
        /// <code>
        /// // Using static method
        /// double[] values = { 1.0, 2.0, 3.0, 4.0, 5.0 };
        /// double average = Calculator.Average(values); // Returns 3.0
        /// 
        /// // Using with List
        /// var list = new List&lt;double&gt; { 10.0, 20.0, 30.0 };
        /// double listAverage = Calculator.Average(list); // Returns 20.0
        /// 
        /// // Handle empty collection
        /// try
        /// {
        ///     Calculator.Average(new double[0]);
        /// }
        /// catch (ArgumentException ex)
        /// {
        ///     Console.WriteLine($"Error: {ex.Message}");
        /// }
        /// </code>
        /// </example>
        public static double Average(IEnumerable<double> numbers)
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers), "Numbers collection cannot be null.");

            var numbersList = new List<double>(numbers);
            if (numbersList.Count == 0)
                throw new ArgumentException("Cannot calculate average of empty collection.", nameof(numbers));

            double sum = 0;
            foreach (var number in numbersList)
            {
                sum += number;
            }

            return sum / numbersList.Count;
        }

        /// <summary>
        /// Finds the maximum value in a collection of numbers.
        /// This is a static method that can be called without creating an instance.
        /// </summary>
        /// <param name="numbers">The collection of numbers to find the maximum from</param>
        /// <returns>The largest number in the collection</returns>
        /// <exception cref="ArgumentNullException">Thrown when the numbers collection is null</exception>
        /// <exception cref="ArgumentException">Thrown when the numbers collection is empty</exception>
        /// <example>
        /// <code>
        /// double[] values = { 1.5, 7.2, 3.8, 9.1, 2.4 };
        /// double max = Calculator.Max(values); // Returns 9.1
        /// 
        /// var negativeNumbers = new[] { -5.0, -1.0, -10.0 };
        /// double maxNegative = Calculator.Max(negativeNumbers); // Returns -1.0
        /// </code>
        /// </example>
        public static double Max(IEnumerable<double> numbers)
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers), "Numbers collection cannot be null.");

            var numbersList = new List<double>(numbers);
            if (numbersList.Count == 0)
                throw new ArgumentException("Cannot find maximum of empty collection.", nameof(numbers));

            double max = numbersList[0];
            for (int i = 1; i < numbersList.Count; i++)
            {
                if (numbersList[i] > max)
                    max = numbersList[i];
            }

            return max;
        }

        /// <summary>
        /// Finds the minimum value in a collection of numbers.
        /// This is a static method that can be called without creating an instance.
        /// </summary>
        /// <param name="numbers">The collection of numbers to find the minimum from</param>
        /// <returns>The smallest number in the collection</returns>
        /// <exception cref="ArgumentNullException">Thrown when the numbers collection is null</exception>
        /// <exception cref="ArgumentException">Thrown when the numbers collection is empty</exception>
        /// <example>
        /// <code>
        /// double[] values = { 1.5, 7.2, 3.8, 9.1, 2.4 };
        /// double min = Calculator.Min(values); // Returns 1.5
        /// 
        /// var mixedNumbers = new[] { -5.0, 10.0, 0.0 };
        /// double minMixed = Calculator.Min(mixedNumbers); // Returns -5.0
        /// </code>
        /// </example>
        public static double Min(IEnumerable<double> numbers)
        {
            if (numbers == null)
                throw new ArgumentNullException(nameof(numbers), "Numbers collection cannot be null.");

            var numbersList = new List<double>(numbers);
            if (numbersList.Count == 0)
                throw new ArgumentException("Cannot find minimum of empty collection.", nameof(numbers));

            double min = numbersList[0];
            for (int i = 1; i < numbersList.Count; i++)
            {
                if (numbersList[i] < min)
                    min = numbersList[i];
            }

            return min;
        }
    }
}