using AutoMapper;
using Session_and_cookie_automapper_asp.net.Models;
using Session_and_cookie_automapper_asp.net.Models.ViewModels;

namespace Session_and_cookie_automapper_asp.net.MappingProfile
{
    public class AppMappingProfile: Profile
    {
        public AppMappingProfile()
        {
            CreateMap<Article, ArticleViewModel>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName))
                .ForMember(dest => dest.PublishedDate, opt => opt.MapFrom(src => src.PublishedDate.ToString("dd.MM.yyyy HH:mm")));
        }
    }
}