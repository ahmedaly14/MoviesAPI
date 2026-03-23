using MediatR;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces;

namespace MoviesAPI.Application.Features.Reviews.Commands.DeleteReview;

public record DeleteReviewCommand(int ReviewId, int RequestingUserId, string RequestingUserRole) : IRequest<Result>;

public class DeleteReviewCommandHandler(IUnitOfWork uow) : IRequestHandler<DeleteReviewCommand, Result>
{
    public async Task<Result> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await uow.Reviews.GetReviewWithUserAsync(request.ReviewId, cancellationToken);
        if (review is null) return Result.NotFound("Review not found.");
        var isOwner = review.UserId == request.RequestingUserId;
        var isAdmin = request.RequestingUserRole is "Admin" or "Moderator";
        if (!isOwner && !isAdmin) return Result.Failure("You can only delete your own reviews.", 403);
        uow.Reviews.Remove(review);
        await uow.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
