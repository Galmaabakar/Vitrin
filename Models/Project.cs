namespace WebApplication1.Models
{
    public class Project
    {
        public required string Title { get; init; }
        public required string Summary { get; init; }
        public string[] Tags { get; init; } = [];
        public string? Url { get; init; }
        public bool InProgress { get; init; }

        public string Initials =>
            string.Concat(Title.Split(' ').Where(w => w.Length > 2).Take(2).Select(w => char.ToUpper(w[0])));
    }
}
