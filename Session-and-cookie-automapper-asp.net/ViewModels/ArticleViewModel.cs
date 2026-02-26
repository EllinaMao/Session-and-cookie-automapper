namespace Session_and_cookie_automapper_asp.net.Models.ViewModels
{
    public class ArticleViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; } 
        public string PublishedDate { get; set; }
    }
}