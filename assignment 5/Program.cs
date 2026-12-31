namespace Program;

using Newtonsoft.Json;
class Program
{
    private static string _data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "mymedia");
    private static string _csvdata = Path.Combine(Environment.CurrentDirectory, "csv exports");
    private static string _datamovies = Path.Combine(_data, "movies.json");
    private static string _datavideogames = Path.Combine(_data, "videogames.json");
    private static string _dataitems = Path.Combine(_csvdata, "unfilteredmedialist.csv");
    private static string _datafilteredmoviesgrenre = Path.Combine(_csvdata, "filteredmoviesgenre.csv");
    private static string _datafilteredmoviesyear = Path.Combine(_csvdata, "filteredmoviesyear.csv");
    private static string _datafilteredvideogamesgenre = Path.Combine(_csvdata, "filteredvideogamesgrenre.csv");
    private static string _datafilteredvideogamesyear = Path.Combine(_csvdata, "filteredvideogamesyear.csv");
    private static List<Movies> _movies = new();
    private static List<VideoGames> _videoGames = new();



    private static void Menu()
    {
        bool starter = true;

        while (starter == true)
        {
            Console.WriteLine("1) list movies & video games");
            Console.WriteLine("2) add movie");
            Console.WriteLine("3) add video game");
            Console.WriteLine("4) list video games");
            Console.WriteLine("5) list movies");
            Console.WriteLine("6) export all media to csv");
            Console.WriteLine("7) export filtered movies (genre or year)");
            Console.WriteLine("8) exoirt filtered videos games (genre or year)");
            Console.WriteLine("9) exit");
            string? choices = Console.ReadLine();

            switch (choices)
            {
                case "1":
                    foreach (MovieItem m in GetAll())
                    {
                        m.DisplayDetails();
                    }
                    break;
                case "2":
                    // create movies
                    _movies.Add(Movies.Create());
                    Saved();
                    break;
                case "3":
                    // create video games
                    _videoGames.Add(VideoGames.videoCreate());
                    Saved();
                    break;
                case "4":
                    foreach (VideoGames v in _videoGames)
                    {
                        v.DisplayDetails();
                    }
                    break;
                case "5":
                    foreach (Movies m in _movies)
                    {
                        m.DisplayDetails();
                    }
                    break;
                case "6":
                    //export all media to csv
                    NofilterCsv();

                    break;
                case "7":
                    //export all movies to csv as filtered (genre or year)
                    SelectMovieCsv();
                    break;
                case "8":
                    // export all video games to csv as filtered (genre or release year)
                    SelectVideoGameCsv();
                    break;
                case "9":
                    //Saved();
                    Console.WriteLine("goodbye!");
                    starter = false;
                    break;
                default:
                    Console.WriteLine("between 1 - 9 please");
                    break;
            }


        }
    }
    public static void SelectVideoGameCsv()
    {
        Console.WriteLine("enter if you want year or genre: ");
        string userinput = Console.ReadLine() ?? "";
        if (userinput == "genre" || userinput == "g")
        {
            Console.WriteLine("what kind of genre: ");
            string userinputgenre = Console.ReadLine() ?? "";
            MediaList videogames = new();
            videogames.AddRange(_videoGames);
            MediaList filtermovies = videogames.MediaWhere(item => item.Genre.Equals(userinputgenre));
            Filteredcsv(filtermovies, _datafilteredvideogamesgenre);
        }
        if(userinput == "year" || userinput == "y")
        {
            Console.WriteLine("what year: ");
            string userinputyear = Console.ReadLine() ?? "";
            MediaList videogames = new();
            videogames.AddRange(_videoGames);
            MediaList filtermovies = videogames.MediaWhere(item => item.Year.Equals(userinputyear));
            Filteredcsv(filtermovies, _datafilteredvideogamesyear);
        }
    }
    public static void SelectMovieCsv()
    {
        Console.WriteLine("enter if you want year or genre: ");
        string userinput = Console.ReadLine() ?? "";
        if (userinput == "genre" || userinput == "g")
        {
            Console.WriteLine("what kind of genre: ");
            string userinputgenre = Console.ReadLine() ?? "";
            MediaList movies = new();
            movies.AddRange(_movies);
            MediaList filtermovies = movies.MediaWhere(item => item.Genre.Equals(userinputgenre));
            Filteredcsv(filtermovies, _datafilteredmoviesgrenre);
        }
        if(userinput == "year" || userinput == "y")
        {
            Console.WriteLine("what year: ");
            string userinputyear = Console.ReadLine() ?? "";
            MediaList movies = new();
            movies.AddRange(_movies);
            MediaList filtermovies = movies.MediaWhere(item => item.Year.Equals(userinputyear));
            Filteredcsv(filtermovies, _datafilteredmoviesyear);
        }
    }
    public static void NofilterCsv()
    {
        //string CustomersCsv = String.Join(",", _movies, _vide);
        //File.WriteAllText(_dataitems, CustomersCsv);
        List<string> nofilterlist = new();
        foreach (MovieItem i in GetAll())
        {
            nofilterlist.Add(i.Title + "," + i.Genre + "," + i.Year);
        }
        
        File.WriteAllLines(_dataitems, nofilterlist);
        Console.WriteLine("exported to csv unfiltered");



    }
    public static void Filteredcsv(MediaList itemsparam, string filepathparam)
    {
        List<String> _filterlist = new();
        foreach (MovieItem i in itemsparam)
        {
            _filterlist.Add(i.Title + "," + i.Genre + "," + i.Year);

        }
        File.WriteAllLines(filepathparam, _filterlist);
    }
    public static MediaList GetAll()
    {
        MediaList list = new();
        list.AddRange(_movies);
        list.AddRange(_videoGames);
        return list;
    }
    private static void Init()
    {
        Directory.CreateDirectory(_data);
        Directory.CreateDirectory(_csvdata);
    }
    private static void Saved()
    {
        string movies = JsonConvert.SerializeObject(_movies);
        string videogames = JsonConvert.SerializeObject(_videoGames);
        File.WriteAllText(_datamovies, movies);
        File.WriteAllText(_datavideogames, videogames);
        Console.WriteLine("saved!");
    }
    private static void Loaded()
    {
        if (File.Exists(_datamovies))
        {

            List<Movies>? loadedmovies = JsonConvert.DeserializeObject<List<Movies>>(File.ReadAllText(_datamovies));
            if (loadedmovies is not null)
            {
                _movies = loadedmovies;
            }
        }
        if (File.Exists(_datavideogames))
        {
            List<VideoGames>? loadedgames = JsonConvert.DeserializeObject<List<VideoGames>>(File.ReadAllText(_datavideogames));
            if (loadedgames is not null)
            {
                _videoGames = loadedgames;
            }
        }
    }





    static void Main(string[] args)
    {

        //    List<Movie_Item> movies = new List<Movie_Item>();
        Init();
        Loaded();
        Menu();
        Saved();



    }

}