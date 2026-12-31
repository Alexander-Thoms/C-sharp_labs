namespace Program;
class VideoGames : MovieItem
{
    public string Platform { get; set; }
    public bool IsMultiplayer { get; set; }
    public VideoGames(string TitleParam, string YearParam, string genreParam, string PlatformParam, bool IsMuliplayerParam) : base(TitleParam, YearParam, genreParam)
    {
        IsMultiplayer = IsMuliplayerParam;
        Platform = PlatformParam;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine($"{Title} {Year} {Genre} {Platform} {(IsMultiplayer ? "yes" : "no")}");
    }

    public static VideoGames videoCreate()
    {
        Console.WriteLine("enter video game name ");
        string? title = Console.ReadLine() ?? "";
        Console.WriteLine("enter video game year ");
        string? year = Console.ReadLine() ?? "";
        Console.WriteLine("enter video game genre ");
        string? genre = Console.ReadLine() ?? "";
        Console.WriteLine("enter video game platform ");
        string? platform = Console.ReadLine() ?? "";
        Console.WriteLine("is the game multiplayer?");
        bool ismulti = Console.ReadLine() == "y";
        return new VideoGames(title, year, genre, platform, ismulti);
    }
    
}