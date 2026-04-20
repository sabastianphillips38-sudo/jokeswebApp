namespace WebApplication1.Models
{
    public class Jokes
    {
        public int id { get; set; }
        public string JokeQuestion { get; set; } = string.Empty;  
        public string JokeAnswer { get; set; } = string.Empty;
        public string Profile { get; set; } = string.Empty;    
        public int Likes { get; set; }

    }
}
