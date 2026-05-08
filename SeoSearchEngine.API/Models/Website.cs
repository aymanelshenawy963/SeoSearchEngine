namespace SeoSearchEngine.API.Models;

public class Website
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Url { get; set; }

    public string Keywords { get; set; }

    public string Description { get; set; }

    public int VisitCount { get; set; }
}
