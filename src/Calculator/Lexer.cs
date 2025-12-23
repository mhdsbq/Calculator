namespace Calculator;

record Token(TokenType Type, int Value = 0);
enum TokenType
{
    Num,
    Add,
    Sub,
    Mul,
    Div,
    Eof
}

class Lexer
{
    public Token[] Tokenize(string input)
    {
        var tokens = new List<Token>();
        for (var i = 0; i < input.Length; i++)
        {
            var ch = input[i];

            if ("+-*/".Contains(ch))
            {
                var token = ch switch
                {
                    '+' => new Token(TokenType.Add),
                    '-' => new Token(TokenType.Sub),
                    '*' => new Token(TokenType.Mul),
                    '/' => new Token(TokenType.Div),
                    _ => throw new Exception()
                };
                tokens.Add(token);
                continue;
            }

            if (!char.IsDigit(ch))
                continue;

            var num = ch - '0';
            while (i + 1 < input.Length && char.IsDigit(input[i + 1]))
            {
                var digit = input[++i] - '0';
                num = num * 10 + digit;
            }
            tokens.Add(new Token(TokenType.Num, num));
        }

        tokens.Add(new Token(TokenType.Eof));
        return [.. tokens];
    }
}