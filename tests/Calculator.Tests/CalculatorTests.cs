using Calculator;

namespace Calculator.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator;
    public CalculatorTests()
    {
        var lexer = new Lexer();
        var parser = new Parser();
        var evaluator = new Evaluator();
        _calculator = new Calculator(lexer, parser, evaluator);
    }

    [Theory]
    [InlineData("1+2", 3)]
    [InlineData("10-5", 5)]
    [InlineData("2*3", 6)]
    [InlineData("8/2", 4)]
    [InlineData("1+2*3", 7)]
    [InlineData("10  -2 /2", 9)]
    public void When_Expression_Is_Valid_Returns_Calculated_Result(string expression, int expected)
    {
        var result = _calculator.Calculate(expression);
        Assert.Equal(expected, result);
    }
}