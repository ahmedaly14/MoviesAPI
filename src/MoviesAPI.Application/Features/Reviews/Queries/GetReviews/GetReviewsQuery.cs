using AutoMapper;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Reviews.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.Reviews.Queries.GetReviews;

public record GetReviewsQuery(MediaType MediaType, int MediaId, PaginationParams Pagination)
    : IRequest<Result<PagedResult<ReviewDto>>>;

public class GetReviewsQueryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<GetReviewsQuery, Result<PagedResult<ReviewDto>>>
{
    public async Task<Result<PagedResult<ReviewDto>>> Handle(GetReviewsQuery request, CancellationToken cancellationToken)
    {
        var paged = await uow.Reviews.GetPagedReviewsAsync(request.MediaType, request.MediaId, request.Pagination, cancellationToken);
        var dtos = mapper.Map<IEnumerable<ReviewDto>>(paged.Items);
        return Result<PagedResult<ReviewDto>>.Success(
            PagedResult<ReviewDto>.Create(dtos, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}
