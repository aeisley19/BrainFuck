class BrainFuck
{
    public static void Main(string[] args)
    {
        TokenScanner scanner = new TokenScanner("<++-],.<<[>>+->>]");

        Parser p = new Parser(scanner.ScanTokens());
        p.Parse();
    }
}
