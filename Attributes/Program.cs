class Program
{
    static void Main(string[] args)
    {
        TypeExplorer explorer = new TypeExplorer();

        Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                  TYPE EXPLORER RESULTS                    ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        explorer.Explore(typeof(string));
        explorer.Explore(typeof(Person));
        explorer.Explore(typeof(Calculator));
    }
}

