class BrainFuck
{
    public static void Main(string[] args)
    {
        Token t = new Token(TokenTypes.SHIFTRIGHT, '*');
        
        Console.WriteLine("Hello world " + t.ToString());
    }
}
