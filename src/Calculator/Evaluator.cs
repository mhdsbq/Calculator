namespace Calculator;

class Evaluator
{
    public int Evaluate(AstNode node)
    {
        return node switch
        {
            AstNumNode numNode => numNode.Value,
            AstAddNode addNode => Evaluate(addNode.Left) + Evaluate(addNode.Right),
            AstSubNode subNode => Evaluate(subNode.Left) - Evaluate(subNode.Right),
            AstMulNode mulNode => Evaluate(mulNode.Left) * Evaluate(mulNode.Right),
            AstDivNode divNode => Evaluate(divNode.Left) / Evaluate(divNode.Right),
            _ => throw new Exception("Invalid AST node")
        };
    }
}