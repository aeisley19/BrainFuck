public enum TokenTypes
{
    SHIFTRIGHT,
    SHIFTLEFT,
    INCREMENT,
    DECREMENT,
    OUTPUT,
    INPUT,
    OPENBRACKETS,
    CLOSEBRACKETS

}

class Token
{
    TokenTypes type;
    char lexeme;
    int line;

    public Token(TokenTypes type, char lexeme)
    {
        this.type = type;    
        this.lexeme = lexeme;
    }

    public override string ToString()
    {
        return line + " " + lexeme;
    }
}