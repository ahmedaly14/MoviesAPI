using AutoMapper;
using MoviesAPI.Application.Features.People.DTOs;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.People.Mappings;

public class PersonMappingProfile : Profile
{
    public PersonMappingProfile()
    {
        CreateMap<Person, PersonDetailDto>();
        CreateMap<Person, PersonSummaryDto>();
    }
}
