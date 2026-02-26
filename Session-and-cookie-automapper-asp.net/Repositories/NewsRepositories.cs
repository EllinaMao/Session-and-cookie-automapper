using Microsoft.EntityFrameworkCore;
using Session_and_cookie_automapper_asp.net.Data;
using Session_and_cookie_automapper_asp.net.Interfaces;
using Session_and_cookie_automapper_asp.net.Models;

namespace Session_and_cookie_automapper_asp.net.Repositories
{
    public class NewsRepository : INews
    {
        private readonly ApplicationDbContext _context;

        public NewsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Article>> GetAllArticlesAsync()
        {
            // Получаем статьи вместе с данными об авторах
            return await _context.Articles
                .Include(a => a.Author)
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();
        }

        public async Task<Article> GetArticleByIdAsync(int id)
        {
            return await _context.Articles
                .Include(a => a.Author)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}