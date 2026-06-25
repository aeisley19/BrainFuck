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

    public Token(TokenTypes type, char? lexeme)
    {
        this.type = type;    
        this.lexeme = lexeme;
    }

    public char? GetLexeme()
    {
        return lexeme;    
    }

    public override string ToString()
    {
        return type + " " + lexeme;
    }
}