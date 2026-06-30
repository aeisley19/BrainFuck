using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.AccessControl;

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
        char? c;
        string remaining;
      //  Loop op = new Loop(sequence);

        //(c, sequence) = op.ParseLoop();

    //    Debug.WriteLine(c + " " + sequence);
        Expression();
     //   Debug.WriteLine(c + " " + remaining);
    }

  //  public (char?, string) Loop(string seq)
   // {

    //}

   /* public (char?, string) Start(string seq)
    {
        string remainder;
        char? c;

        (c, remainder) = Expression(seq);    

        if(Expression(seq).Item2 is not null)
        {
            Debug.WriteLine("DONE");
        }
    } */
    public char? Expression()
    {
        char? c;
        string remainder = "";
        
       /* if(Operator() is not null)
        {
            (c, remainder) = Operator(seq);
        } 
        else if(Loop(seq).Item1 is not null)
        {
            Debug.WriteLine("Loop");
            (c, remainder) = Loop(seq);
        }

        if(Expression(remainder).Item1 is not null)
        {
            Debug.WriteLine("WOO");
            return Expression(seq);
        }
*/

        if(Operator() is not null || Loop() is not null)
        {
            Debug.WriteLine("Expression -> Operator|Loop Expression");
            Expression();
        }

        return null;
    }

    public char? Loop()
    {
        if(currentToken.GetLexeme() == '[')
        {
            Advance();
            if(Expression() is not null)
            {
                if(currentToken.GetLexeme() == ']')
                {
                    Advance();
                    Debug.WriteLine("Loop -> [" + " Expression ]");
                    return currentToken.GetLexeme();
                }
            }
        }

        return null;
    }

    public char? Operator()
    {
        char?[] TERMINALS = ['+', '-', '>', '<', '.', ',']; 
        Token terminal = currentToken;

        if(TERMINALS.Contains(currentToken.GetLexeme()))
        {
            Advance();
            Debug.WriteLine("Operator -> " + terminal.GetLexeme());
            return terminal.GetLexeme();
        }

        return null;
    }

    private void Advance()
    {
        currentToken = tokens[current++];
    }
}