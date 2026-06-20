class BrainFuck
{
    public static void Main(string[] args)
    {
       // Token t = new Token(TokenTypes.SHIFTRIGHT, '*');
        
        //Console.WriteLine("Hello world " + t.ToString());

        TokenScanner scanner = new TokenScanner("+++---...<<<>      abcdefgh>>");

        foreach(Token token in scanner.ScanTokens())
        {
            Console.WriteLine(token.ToString());
        }
    }
}
