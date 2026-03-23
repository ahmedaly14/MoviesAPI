using AutoMapper;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Mappings;

public record GenreDto(int Id, string Name, string Slug);
public record LanguageDto(int Id, string Code, string EnglishName, string NativeName);
public record CountryDto(int Id, string Code, string EnglishName);

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Genre, GenreDto>()
            .ConstructUsing(g => new GenreDto(g.Id, g.Name, g.Slug));

        CreateMap<Language, LanguageDto>()
            .ConstructUsing(l => new LanguageDto(l.Id, l.Code, l.EnglishName, l.NativeName));

        CreateMap<Country, CountryDto>()
            .ConstructUsing(c => new CountryDto(c.Id, c.Code, c.EnglishName));
    }
}
