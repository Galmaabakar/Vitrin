namespace WebApplication1.Models
{
    public class SkillGroup
    {
        public required string Name { get; init; }
        public required string Description { get; init; }
        public required string[] Skills { get; init; }
    }
}
