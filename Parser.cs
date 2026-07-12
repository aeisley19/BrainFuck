using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Security.Cryptography;

class Parser
{
    private List<Token> tokens;
    private Token currentToken;
    private int current = 0;

    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;
        currentToken = tokens[0];     
    }

    public void Parse()
    {
      //  Debug.WriteLine(Start());
        Debug.WriteLine("Made it here." + currentToken.GetLexeme());

        if(Start())
        {
            Debug.WriteLine("YOU WIN!");
        } else
        {
            if(currentToken.GetLexeme() == ']')
            {
                throw new  Exception("Syntax Error at position " + currentToken.GetPosition() + 
                ": Unexpected token " + currentToken.GetLexeme());
            }
        }
    }
//
    public bool Start()
    {
        if(Expression())
        {
            if(currentToken.GetTokenType() == TokenTypes.EOF)
            {
                return true;
            }
            Debug.WriteLine("HERE");
        }

        return false;
    }

    public bool Expression()
    {
        Debug.WriteLine("Expression");
        bool inExpression = true;

        while(inExpression)
        {
            inExpression = Term();
        }

        return true;
    }
    
    public bool Term()
    {
        Debug.WriteLine("TERM");
        bool isTerm = Loop() || Operator();

        Debug.WriteLine(!isTerm && currentToken.GetLexeme() == ']');

        return isTerm;
    }

    public bool Loop()
    {
        if(currentToken.GetLexeme() == '[')
        {
            Debug.WriteLine("Loop Open" + currentToken);
            int openLoopPosition = currentToken.GetPosition();

            Advance();

            if(Expression())
            {
                if(currentToken.GetLexeme() == ']')
                {
                    Debug.WriteLine("Loop Close" + currentToken);
                    Advance();

                    return true;
                }
                else
                {
                    throw new Exception("Syntax Error at position " + openLoopPosition + 
                    ": Expected ']' ");
                }
            }
        }

        return false;
    }

    public bool Operator()
    {
        char?[] TERMINALS = ['+', '-', '>', '<', '.', ',']; 

        if(TERMINALS.Contains(currentToken.GetLexeme()))
        {
            Debug.WriteLine("operator " + currentToken + currentToken.GetPosition());
            Advance();
            return true;
        }

        return false;
    }

    private void Advance()
    {
        current++;
        currentToken = tokens[current];
    }

    public void Match()
    {
        
    }
}