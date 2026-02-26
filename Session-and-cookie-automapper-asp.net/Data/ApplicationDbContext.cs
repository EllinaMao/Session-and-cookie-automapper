using Microsoft.EntityFrameworkCore;
using Session_and_cookie_automapper_asp.net.Models;

namespace Session_and_cookie_automapper_asp.net.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Author> Authors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FullName = "Саша Астаповка" },
                new Author { Id = 2, FullName = "Георгий Носочков" }
            );

            modelBuilder.Entity<Article>().HasData(
                new Article
                {
                    Id = 1,
                    Title = "Божественная комедия",
                    Content = "Данте главный герой серии Devil May Cry. Сын демона Спарды и земной женщины Евы. У него есть старший брат-близнец Вергилий. Данте - никто иной, как охотник на демонов; он гоняется за теми, кто убил его мать и поработил брата.",
                    PublishedDate = new DateTime(2026, 2, 20, 14, 30, 0),
                    AuthorId = 1
                },
                new Article
                {
                    Id = 2,
                    Title = "Ли Сан",
                    Content = "Ли Сан выглядит как довольно щуплый высокий мужчина. Его лицо всегда выглядит бесконечно уставшим, об этом дают понять огромные синяки под глазами и не сходящая с Ли Сана угрюмая гримаса.\r\n\r\nОдет он в классическую форму Грешника Компании Лимбус, носит красный галстук и имеет нашивку \"No.1\" на плаще. Также всегда при нем и личный кинжал.",
                    PublishedDate = new DateTime(2026, 2, 25, 10, 0, 0),
                    AuthorId = 2
                },
                new Article
                {
                    Id = 3,
                    Title = "Уникальное здравомыслие И Исана\r\n",
                    Content = "Насколько я знаю, И Исан - первый 00, у которого уникальное здравомыслие. А также первый ID, который полностью инвертирует условия получения/потери здравомыслия. Негативный навык монеты 3 делает его первым 00, у которого есть Негативные Монеты, а? И условия финальной силы заставляют его \"выбрасывать орла\", это концептуально интересно ID\r\n\r\nПроигрышные ID в столкновениях подпитывают SP врагов, а это значит, что их конкретная ниша - это 1) Враги с негативными монетами и 2) Встречи с аномалиями. Не стоит ожидать, что он будет потрясающим для обычных боев и боссов, таких как кровожадные демоны из Канто 7",
                    PublishedDate = new DateTime(2026, 2, 26, 18, 15, 0),
                    AuthorId = 2
                }
            );
        }
    }
}
