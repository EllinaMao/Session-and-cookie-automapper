using Session_and_cookie_automapper_asp.net.Models;

namespace Session_and_cookie_automapper_asp.net.Interfaces
{
    public interface INews
    {
        Task<IEnumerable<Article>> GetAllArticlesAsync();
        Task<Article> GetArticleByIdAsync(int id);
    }
}