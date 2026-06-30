using System.Data;

abstract class GrammerRule
{
    protected List<Token> tokens;

    public GrammerRule(List<Token> tokens)
    {
        this.tokens = tokens;
    }

    protected abstract void Evaluate();
}