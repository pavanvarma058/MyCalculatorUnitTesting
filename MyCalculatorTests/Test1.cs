using MyCalculatorApp;

namespace MyCalculatorTests;

[TestClass]
public sealed class CalculatorTests
{
    [TestMethod]
    public void AddTest()
    {
        Calculator calc = new Calculator();
        Assert.AreEqual(4, calc.Add(2, 2));
    }
    
    [TestMethod]
    public void SubtractTest()
    {
        Calculator calc = new Calculator();
        Assert.AreEqual(0, calc.Subtract(2, 2));
    }

    [TestMethod]
    public void FactorialTest()
    {
        Calculator calc = new Calculator();
        Assert.AreEqual(120, calc.factorial(5));
    }
}