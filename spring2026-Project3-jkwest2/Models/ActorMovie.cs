namespace spring2026_Project3_jkwest2.Models;

public class ActorMovie
{
    public int Id { get; set; }
    public int ActorId { get; set; }
    public int MovieId { get; set; }

    public Actor? Actor { get; set; }
    public Movie? Movie { get; set; }
}
