public record Book
{
    public int Id { get; init; }
    public string Title { get; init; }
    public string Author { get; init; }
    public bool IsAvailable { get; init; }
    public DateTime PublishedDate { get; init; }
}