public enum TokenTypes
{
    SHIFTRIGHT,
    SHIFTLEFT,
    INCREMENT,
    DECREMENT,
    OUTPUT,
    INPUT,
    OPENBRACKETS,
    CLOSEBRACKETS,
    EOF
}

class Token
{
    private TokenTypes type;
    private char? lexeme;
    private int position;

    public Token(TokenTypes type, char? lexeme, int position)
    {
        this.type = type;    
        this.lexeme = lexeme;
        this.position = position;
    }

    public char? GetLexeme()
    {
        return lexeme;    
    }

    public TokenTypes GetTokenType()
    {
        return type;
    } 
    public override string ToString()
    {
        return type + " " + lexeme;
    }

    public int GetPosition()
    {
        return position;
    }
}