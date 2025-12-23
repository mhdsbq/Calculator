namespace Calculator;

abstract record AstNode();
abstract record AstBinaryNode(AstNode Left, AstNode Right) : AstNode;

record AstNumNode(int Value) : AstNode;
record AstAddNode(AstNode Left, AstNode Right): AstBinaryNode(Left, Right);
record AstSubNode(AstNode Left, AstNode Right): AstBinaryNode(Left, Right);
record AstMulNode(AstNode Left, AstNode Right): AstBinaryNode(Left, Right);
record AstDivNode(AstNode Left, AstNode Right): AstBinaryNode(Left, Right);

class Parser()
{
    private int Index = 0;
    private Token[] Tokens = [];
    public AstNode Parse(Token[] tokens)
    {
        Tokens = tokens;
        Index = 0;
        return ParseAdd();
    }

    private Token Peek() => Tokens[Index];
    private Token Eat(TokenType? type = null)
    {
        if(type is null) 
            return Tokens[Index++];
        
        if(type != Tokens[Index].Type)
            throw new Exception($"Unexpected token: {Tokens[Index].Type}, expected: {type}");

        return Tokens[Index++];
    }

    private AstNode ParseAdd()
    {
        var node = ParseMul();

        while (Peek().Type is TokenType.Add or TokenType.Sub)
        {
            var op = Eat();
            var right = ParseMul();
            node = op.Type switch
            {
                TokenType.Add => new AstAddNode(node, right),
                TokenType.Sub => new AstSubNode(node, right),
                _ => throw new Exception()
            };
        }

        return node;
    }

    private AstNode ParseMul()
    {
        var node = ParseNum();

        while (Peek().Type is TokenType.Mul or TokenType.Div)
        {
            var op = Eat();
            var right = ParseNum();
            node = op.Type switch
            {
                TokenType.Mul => new AstMulNode(node, right),
                TokenType.Div => new AstDivNode(node, right),
                _ => throw new Exception()
            };
        }

        return node;
    }

    private AstNode ParseNum()
    {
        return new AstNumNode(Eat(TokenType.Num).Value);
    }
}

