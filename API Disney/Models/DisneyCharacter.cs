namespace API_Disney.Models
{
    public class DisneyCharacter
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public List<string>? Films { get; set; }
        public List<string>? TvShows { get; set; }
        public string? Image { get; set; }
    }
}
