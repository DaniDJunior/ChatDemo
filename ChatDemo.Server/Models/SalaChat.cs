namespace ChatDemo.Server.Models
{
    public class SalaChat
    {
        public Guid id { get; set; }
        public string name { get; set; }

        public List<UserChat> users { get; set; }

        public SalaChat()
        {
            users = new List<UserChat>();
        }
    }
}
