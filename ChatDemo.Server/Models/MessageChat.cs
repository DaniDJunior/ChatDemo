namespace ChatDemo.Server.Models
{
    public class MessageChat
    {
        public Guid id { get; set; }
        public UserChat user { get; set; }
        public string message { get; set; }
        public DateTime date { get; set; }
    }
}
