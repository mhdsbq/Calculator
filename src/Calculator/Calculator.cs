namespace Calculator;

class Calculator(Lexer lexer, Parser parser, Evaluator evaluator)
{
    public int Calculate(string input)
    {
        var tokens = lexer.Tokenize(input);
        var ast = parser.Parse(tokens);
        return evaluator.Evaluate(ast);
    }   
}