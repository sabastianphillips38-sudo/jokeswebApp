namespace WebApplication1.Models
{
    public class JokeVote
    {
        public int Id { get; set; }
        public int JokeId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsLike { get; set; }
    }
}
