namespace Session_and_cookie_automapper_asp.net.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public ICollection<Article> Articles { get; set; }
    }
}
