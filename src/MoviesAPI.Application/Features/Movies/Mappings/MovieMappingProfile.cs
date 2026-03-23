using AutoMapper;
using MoviesAPI.Application.Features.Movies.DTOs;
using MoviesAPI.Application.Mappings;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.Movies.Mappings;

public class MovieMappingProfile : Profile
{
    public MovieMappingProfile()
    {
        CreateMap<Genre, GenreDto>()
            .ConstructUsing(g => new GenreDto(g.Id, g.Name, g.Slug));

        CreateMap<Language, LanguageDto>()
            .ConstructUsing(l => new LanguageDto(l.Id, l.Code, l.EnglishName, l.NativeName));

        CreateMap<MovieCast, CastMemberDto>()
            .ConstructUsing(src => new CastMemberDto(
                src.PersonId,
                src.Person != null ? src.Person.Name : string.Empty,
                src.Person != null ? src.Person.ProfilePath : null,
                src.Character,
                src.CastOrder));

        CreateMap<MovieCrew, CrewMemberDto>()
            .ConstructUsing(src => new CrewMemberDto(
                src.PersonId,
                src.Person != null ? src.Person.Name : string.Empty,
                src.Person != null ? src.Person.ProfilePath : null,
                src.Department,
                src.Job));

        CreateMap<Movie, MovieSummaryDto>()
            .ForMember(d => d.Genres, opt => opt.MapFrom(src => src.Genres));

        CreateMap<Movie, MovieDetailDto>()
            .ForMember(d => d.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(d => d.Genres,   opt => opt.MapFrom(src => src.Genres))
            .ForMember(d => d.TopCast,  opt => opt.MapFrom(src =>
                src.Cast.OrderBy(c => c.CastOrder).Take(10)))
            .ForMember(d => d.KeyCrew,  opt => opt.MapFrom(src =>
                src.Crew.Where(c => c.Job == "Director" || c.Job == "Screenplay" || c.Job == "Producer")));
    }
}
