 namespace Program;
 class Movies : MovieItem
{
    public string Director {get; set;}
    public int Runtime { get; set; }

    public Movies(string TitleParam, string YearParam, string GenreParam, string DirectorParam, int RunTimeParam) : base(TitleParam, YearParam, GenreParam)
    {
        Director = DirectorParam;
        Runtime = RunTimeParam;

    }
    public override void DisplayDetails()
    {
        Console.WriteLine($"{Title} {Year} {Genre} {Director} {Runtime}");
    }
    public static Movies Create()
    {
        Console.WriteLine("enter title:");
        string? title = Console.ReadLine() ?? "";
        Console.WriteLine("enter year");
        string? year = Console.ReadLine() ?? "";
        Console.WriteLine("enter genre");
        string? genre = Console.ReadLine() ?? "";
        Console.WriteLine("enter director");
        string? director = Console.ReadLine() ?? "";
        Console.WriteLine("enter runtime");
        int runtime = int.Parse(Console.ReadLine() ?? "");
        return new Movies(title, year, genre, director, runtime);

    }

}
