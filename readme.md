# Calculator - AST & Parsing

A C# calculator that demonstrates **Abstract Syntax Trees (AST)** and **parsing** concepts through three phases: tokenization, parsing, and evaluation.

## How It Works

1. **Lexer** - Converts input string into tokens: `"1+2*3"` → `[Num(1), Add, Num(2), Mul, Num(3)]`
2. **Parser** - Builds an AST respecting operator precedence:
   ```
         Add
        /   \
    Num(1)  Mul
            /  \
        Num(2) Num(3)
   ```
3. **Evaluator** - Traverses AST to compute result: `1 + (2 * 3) = 7`

## Usage

```csharp
var calculator = new Calculator(new Lexer(), new Parser(), new Evaluator());
int result = calculator.Calculate("1+2*3");  // 7
```

Run interactively:
```bash
dotnet run --project src/Calculator/Calculator.csproj
```

## Testing

```bash
dotnet test tests/Calculator.Tests/Calculator.Tests.csproj
```

Supports: `+`, `-`, `*`, `/` with proper operator precedence.

## Key Files

- `Lexer.cs` - Tokenization
- `Parser.cs` - Recursive descent parsing & AST generation
- `Evaluator.cs` - AST evaluation with pattern matching
