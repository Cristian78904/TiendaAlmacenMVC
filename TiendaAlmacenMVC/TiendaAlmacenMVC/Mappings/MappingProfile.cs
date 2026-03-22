using AutoMapper;
using TiendaAlmacenMVC.DTOs;
using TiendaAlmacenMVC.Models;

namespace TiendaAlmacenMVC.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Article, ArticleDto>().ReverseMap();
        }
    }
}