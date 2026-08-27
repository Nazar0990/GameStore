namespace GameStore.Models;

public class Game
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public decimal Price { get; set; }

    public int ReleaseYear { get; set; }

    public int DeveloperId { get; set; }

    public Developer Developer { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}