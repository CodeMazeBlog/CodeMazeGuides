using System.Text.Json;

namespace Tests;

public class StronglyTypedIdUnitTests
{
    private const string CommentGuid = "5c6a8f59-02c1-4f5b-bc85-bfea9ed3a6e4";
    private const string UserGuid = "3b3b1a5d-6cd1-42f2-9331-fc6f716e9a2c";

    private readonly StronglyTypedCommentService _stronglyTypedIdCommentService = new();
    private readonly PrimitiveCommentService _commentService = new();

    [Fact]
    public void GivenValidCommentIdAndUserId_WhenGettingSingleUserComment_ThenReturnCommentForStronglyTypedId()
    {
        var comment = _stronglyTypedIdCommentService
            .GetSingleUserComment(CommentId.Parse(CommentGuid), UserId.Parse(UserGuid));

        Assert.Equal("First comment made by user.", comment.Text);
    }

    [Fact]
    public void GivenUnknownCommentId_WhenGettingSingleUserComment_ThenThrowKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(()
            => _stronglyTypedIdCommentService.GetSingleUserComment(CommentId.New(), UserId.Parse(UserGuid)));
    }

    [Fact]
    public void GivenMixedUpPrimitiveIds_WhenGettingSingleUserComment_ThenValidIdsFindNothing()
    {
        Assert.Throws<KeyNotFoundException>(()
            => _commentService.GetSingleUserComment(Guid.Parse(CommentGuid), Guid.Parse(UserGuid)));
    }

    [Fact]
    public void GivenParameterlessConstructor_WhenCreatingId_ThenIdIsEmpty()
    {
        Assert.Equal(CommentId.Empty, new CommentId());
        Assert.Equal(Guid.Empty, new CommentId().Value);
    }

    [Fact]
    public void GivenUserWithStronglyTypedId_WhenSerialized_ThenIdIsPlainValue()
    {
        var json = JsonSerializer.Serialize(new User { Id = UserId.Parse(UserGuid), Name = "Ana" });

        Assert.Equal($$"""{"Id":"{{UserGuid}}","Name":"Ana","Comments":null}""", json);
    }

    [Fact]
    public void GivenGlobalDefault_WhenCreatingId_ThenBackingFieldIsString()
    {
        var userId = new WithGlobalDefault.Library.UserId("user-42");

        Assert.Equal("user-42", userId.Value);
    }
}
