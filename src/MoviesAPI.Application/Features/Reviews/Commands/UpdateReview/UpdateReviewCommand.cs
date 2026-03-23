using AutoMapper;
using FluentValidation;
using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Reviews.DTOs;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Reviews.Commands.UpdateReview;

public record UpdateReviewCommand(int ReviewId, int RequestingUserId, string RequestingUserRole, string Title, string Body, int Rating, bool ContainsSpoilers)
    : IRequest<Result<ReviewDto>>;

public class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
{
    public UpdateReviewCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(10000);
        RuleFor(x => x.Rating).InclusiveBetween(1, 10);
    }
}

public class UpdateReviewCommandHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<UpdateReviewCommand, Result<ReviewDto>>
{
    public async Task<Result<ReviewDto>> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await uow.Reviews.GetReviewWithUserAsync(request.ReviewId, cancellationToken);
        if (review is null) return Result<ReviewDto>.NotFound("Review not found.");

        var isOwner = review.UserId == request.RequestingUserId;
        var isAdmin = request.RequestingUserRole is "Admin" or "Moderator";
        if (!isOwner && !isAdmin) return Result<ReviewDto>.Forbidden("You can only edit your own reviews.");

        review.Title = request.Title;
        review.Body = request.Body;
        review.Rating = request.Rating;
        review.ContainsSpoilers = request.ContainsSpoilers;

        uow.Reviews.Update(review);
        await uow.SaveChangesAsync(cancellationToken);
        return Result<ReviewDto>.Success(mapper.Map<ReviewDto>(review));
    }
}
