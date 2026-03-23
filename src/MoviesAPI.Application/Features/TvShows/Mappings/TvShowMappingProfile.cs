using AutoMapper;
using MoviesAPI.Application.Features.TvShows.DTOs;
using MoviesAPI.Application.Mappings;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.TvShows.Mappings;

public class TvShowMappingProfile : Profile
{
    public TvShowMappingProfile()
    {
        CreateMap<Genre, GenreDto>()
            .ConstructUsing(g => new GenreDto(g.Id, g.Name, g.Slug));

        CreateMap<Language, LanguageDto>()
            .ConstructUsing(l => new LanguageDto(l.Id, l.Code, l.EnglishName, l.NativeName));

        CreateMap<TvShowCast, TvCastMemberDto>()
            .ForMember(d => d.Name,   opt => opt.MapFrom(src => src.Person.Name))
            .ForMember(d => d.ProfilePath, opt => opt.MapFrom(src => src.Person.ProfilePath));

        CreateMap<Episode, EpisodeDto>();

        CreateMap<Season, SeasonSummaryDto>();

        CreateMap<Season, SeasonDetailDto>()
            .ForMember(d => d.Episodes, opt => opt.MapFrom(src =>
                src.Episodes.OrderBy(e => e.EpisodeNumber)));

        CreateMap<TvShow, TvShowSummaryDto>()
            .ForMember(d => d.Genres, opt => opt.MapFrom(src => src.Genres));

        CreateMap<TvShow, TvShowDetailDto>()
            .ForMember(d => d.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(d => d.Genres,   opt => opt.MapFrom(src => src.Genres))
            .ForMember(d => d.Seasons,  opt => opt.MapFrom(src =>
                src.Seasons.OrderBy(s => s.SeasonNumber)))
            .ForMember(d => d.TopCast,  opt => opt.MapFrom(src =>
                src.Cast.Take(10)));
    }
}
