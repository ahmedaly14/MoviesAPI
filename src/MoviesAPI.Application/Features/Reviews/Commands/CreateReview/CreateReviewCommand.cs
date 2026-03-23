using AutoMapper;
using FluentValidation;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Reviews.DTOs;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Features.Reviews.Commands.CreateReview;

public record CreateReviewCommand(int UserId, MediaType MediaType, int MediaId, string Title, string Body, int Rating, bool ContainsSpoilers)
    : IRequest<Result<ReviewDto>>;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(10000);
        RuleFor(x => x.Rating).InclusiveBetween(1, 10).WithMessage("Rating must be between 1 and 10.");
        RuleFor(x => x.MediaId).GreaterThan(0);
    }
}

public class CreateReviewCommandHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<CreateReviewCommand, Result<ReviewDto>>
{
    public async Task<Result<ReviewDto>> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var alreadyReviewed = await uow.Reviews.UserHasReviewedAsync(request.UserId, request.MediaType, request.MediaId, cancellationToken);
        if (alreadyReviewed) return Result<ReviewDto>.Failure("You have already reviewed this title.");

        var review = new Review
        {
            UserId = request.UserId, MediaType = request.MediaType, MediaId = request.MediaId,
            Title = request.Title, Body = request.Body, Rating = request.Rating,
            ContainsSpoilers = request.ContainsSpoilers,
            MovieId = request.MediaType == MediaType.Movie ? request.MediaId : null,
            TvShowId = request.MediaType == MediaType.TvShow ? request.MediaId : null
        };

        await uow.Reviews.AddAsync(review, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        var created = await uow.Reviews.GetReviewWithUserAsync(review.Id, cancellationToken);
        return Result<ReviewDto>.Success(mapper.Map<ReviewDto>(created!));
    }
}
