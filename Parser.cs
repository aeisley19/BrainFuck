using System.ComponentModel.DataAnnotations;

class Parser
{
    private List<Token> tokens;
    private int current = 0;

    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;     
    }

    private Token GetNextToken()
    {
        return new Token(TokenTypes.SHIFTLEFT, '>');
    }

    class Operator
    {
        private readonly char?[] TERMINALS = ['+', '-', '>', '<', '.', ',']; 
        private readonly TokensDependency tokens;
        private Token? terminal;

        public Operator(TokensDependency tokens)
        {
            this.tokens = tokens;
        }

        public Operator? Evaluate()
        {
            terminal = tokens.GetCurrentToken();

            if(TERMINALS.Contains(terminal.GetLexeme())) {
                tokens.Increment();
                return this;
            }

            return null;
        }
    }

    class Loop
    {
        
    }
}