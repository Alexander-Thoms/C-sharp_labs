namespace Program;
public class MediaList : List<MovieItem>
{
    
    public MediaList MediaWhere(Func<MovieItem, bool> criteria)
{
    MediaList filteredList = new MediaList();
    foreach (MovieItem item in this)
    {
        if (criteria(item))
        {
            filteredList.Add(item);
        }
    }
    return filteredList;
}
}