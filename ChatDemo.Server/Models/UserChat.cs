namespace ChatDemo.Server.Models
{
    public class UserChat
    {
        public string id { get; set; }
        public string name { get; set; }
        public DateTime connected_at { get; set; }
        public Guid? salaId { get; set; }
    }
}
