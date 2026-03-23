using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.People.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Application.Features.People.Queries;

public record GetPersonByIdQuery(int Id) : IRequest<Result<PersonDetailDto>>;

public class GetPersonByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetPersonByIdQuery, Result<PersonDetailDto>>
{
    public async Task<Result<PersonDetailDto>> Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
    {
        var person = await uow.Repository<Person>().GetByIdAsync(request.Id, cancellationToken);
        if (person is null) return Result<PersonDetailDto>.NotFound($"Person {request.Id} not found.");
        return Result<PersonDetailDto>.Success(mapper.Map<PersonDetailDto>(person));
    }
}
