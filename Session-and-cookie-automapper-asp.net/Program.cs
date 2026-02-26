using Microsoft.EntityFrameworkCore;
using Session_and_cookie_automapper_asp.net.Data;
using Session_and_cookie_automapper_asp.net.Interfaces;
using Session_and_cookie_automapper_asp.net.MappingProfile;
using Session_and_cookie_automapper_asp.net.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddAutoMapper(typeof(AppMappingProfile));
builder.Services.AddScoped<INews, NewsRepository>();
builder.Services.AddControllersWithViews();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

/*
 Представим, что у вас есть личный Блог. Для имитации блога, вы можете создать список (List<News>) новостей и просто вывести их на страницу, так же используйте элементарный шаблон.  

Реализуйте страницу "Настройки чтения", на которой пользователь может выбрать предпочитаемый способ чтения блога: светлую или темную тему. Когда пользователь выбирает свой способ чтения и сохраняет настройки, они сохраняются в Cookie, чтобы они могли быть использованы при следующем посещении сайта.

 */