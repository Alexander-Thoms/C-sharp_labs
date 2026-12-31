namespace Program;
public class MovieItem
{
    public string Title{get; set;}
    public string Year{get; set;}
    public string Genre{get; set;}
    public MovieItem(string TitleParam, string YearParam, string GenreParam)
    {
        Title = TitleParam;
        Year = YearParam;
        Genre = GenreParam;
    }
    public virtual void DisplayDetails()
    {
        Console.WriteLine($"{Title} {Year} {Genre}");
    }

}
