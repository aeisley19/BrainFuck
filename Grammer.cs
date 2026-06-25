using System.Data;

abstract class Grammer
{
    protected List<Token> tokens;

    public Grammer(List<Token> tokens)
    {
        this.tokens = tokens;
    }

    protected abstract void Evaluate();
}