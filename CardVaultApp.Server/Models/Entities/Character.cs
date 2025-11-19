namespace CardVaultApp.Server.Models
{
    public class Character
    {
        public int Id { get; set; }
        public string? ImageName { get; set; }
        public string Name { get; set; }
        public string Summary { get; set; }
        public string Personality { get; set; }
        public string Scenario { get; set; }
        public string GreetingMessage { get; set; }
        public string ExampleMessages { get; set; }
        public List<Tag> Tags { get; } = [];
    }
}
