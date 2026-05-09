using AutoMapper;
using BlogSystem.Backend.Dtos;
using BlogSystem.Backend.Entities;

namespace BlogSystem.Backend.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ApplicationUser, UserResponseDto>();

            CreateMap<BlogPost, BlogPostResponseDto>()
                     .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(Src => Src.Category.Name))
                     .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags.Select(t => t.Name).ToList()));

            CreateMap<UpdateDto, BlogPost>();
        }
    }
}
