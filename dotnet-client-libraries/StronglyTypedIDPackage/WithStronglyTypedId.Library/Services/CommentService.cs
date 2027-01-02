using WithStronglyTypedId.Library.Models;

namespace WithStronglyTypedId.Library.Services;

public class CommentService
{
    private static readonly List<Comment> _comments =
    [
        new()
        {
            Id = CommentId.Parse("5c6a8f59-02c1-4f5b-bc85-bfea9ed3a6e4"),
            Text = "First comment made by user.",
            UserId = UserId.Parse("3b3b1a5d-6cd1-42f2-9331-fc6f716e9a2c")
        }
    ];

    public Comment GetSingleUserComment(CommentId commentId, UserId userId)
    {
        var comment = _comments
            .FirstOrDefault(comment => comment.Id == commentId
                            && comment.UserId == userId);

        return comment ?? throw new KeyNotFoundException("Comment not found.");
    }
}
