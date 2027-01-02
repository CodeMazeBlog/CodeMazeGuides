using System.Text.Json;
using WithStronglyTypedId.Library.Models;
using WithStronglyTypedId.Library.Services;

var commentId = CommentId.Parse("5c6a8f59-02c1-4f5b-bc85-bfea9ed3a6e4");
var userId = UserId.Parse("3b3b1a5d-6cd1-42f2-9331-fc6f716e9a2c");

var comment = new CommentService().GetSingleUserComment(commentId, userId);

Console.WriteLine(comment.Text);

var user = new User { Id = userId, Name = "Ana" };

Console.WriteLine(JsonSerializer.Serialize(user));
