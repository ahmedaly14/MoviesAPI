using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Reviews.Commands.LikeReview;

public record LikeReviewCommand(int ReviewId, int UserId) : IRequest<Result>;

public class LikeReviewCommandHandler(IUnitOfWork uow) : IRequestHandler<LikeReviewCommand, Result>
{
    public async Task<Result> Handle(LikeReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await uow.Reviews.GetByIdAsync(request.ReviewId, cancellationToken);
        if (review is null) return Result.NotFound("Review not found.");
        review.LikeCount++;
        uow.Reviews.Update(review);
        await uow.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
