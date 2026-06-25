using System.Dynamic;

class TokensDependency
{
    private List<Token> tokens;
    private int current = 0;

    public TokensDependency(List<Token> tokens)
    {
        this.tokens = tokens;    
    }

    public void Increment()
    {
        current++;
    }

    public Token GetCurrentToken()
    {
        return tokens[current];
    }
}