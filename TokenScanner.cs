class TokenScanner
{
    private string source;
    private int current = 0;
    private List<Token> tokens = new List<Token>();

    public TokenScanner(string source)
    {
        this.source = source;
    }

    private void ScanToken(char lexeme)
    {
        switch(lexeme)
        {
            case '>':
                AddToken(TokenTypes.SHIFTRIGHT, lexeme);
                break;
            case '<':
                AddToken(TokenTypes.SHIFTLEFT, lexeme);
                break;
            case '+':
                AddToken(TokenTypes.INCREMENT, lexeme);
                break;
            case '-':
                AddToken(TokenTypes.DECREMENT, lexeme);
                break;
            case '.':
                AddToken(TokenTypes.OUTPUT, lexeme);
                break;
            case ',':
                AddToken(TokenTypes.INPUT, lexeme);
                break;
            case '[':
                AddToken(TokenTypes.OPENBRACKETS, lexeme);
                break;
            case ']':
                AddToken(TokenTypes.CLOSEBRACKETS, lexeme);
                break;
        }
    }

    private void AddToken(TokenTypes type, char lexeme)
    {
        tokens.Add(new Token(type, lexeme)); 
        //Token;   
    }


}