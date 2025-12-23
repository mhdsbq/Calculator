using Calculator;

Console.Write("Expression: ");
string input = Console.ReadLine()!;

var lexer = new Lexer();
var parser = new Parser();
var evaluator = new Evaluator();
var calculator = new Calculator.Calculator(lexer, parser, evaluator);

var result = calculator.Calculate(input);

Console.WriteLine($"Result: {result}");