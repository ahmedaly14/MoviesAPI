using AutoMapper;
using MoviesAPI.Application.Features.Reviews.DTOs;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Reviews.Mappings;

public class ReviewMappingProfile : Profile
{
    public ReviewMappingProfile()
    {
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.Username,   opt => opt.MapFrom(src => src.User.Username))
            .ForMember(d => d.UserAvatar, opt => opt.MapFrom(src => src.User.AvatarUrl));
    }
}
