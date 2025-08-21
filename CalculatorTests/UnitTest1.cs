using Xunit;
using Calculator;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsCorrectSum()
    {
        var calc = new Calculator2();
        var result = calc.Add(2, 3);
        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        var calc = new Calculator2();
        Assert.Throws<DivideByZeroException>(() => calc.Divide(10, 0));
    }

    [Fact]
    public void Subtract_ReturnsCorrectAns()
    {
        var calc = new Calculator2();
        var result = calc.Subtract(8, 3);
        Assert.Equal(5, result);
    }

    [Fact]
    public void Multiply_ReturnsCorrectProduct()
    {
        var calc = new Calculator2();
        var result = calc.Multiply(2, 3);
        Assert.Equal(6, result);
    }
}
