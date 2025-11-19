using Microsoft.Extensions.Hosting;

namespace CardVaultApp.Server.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Character> Characters { get; } = [];
}