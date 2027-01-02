using StronglyTypedIds;

[assembly: StronglyTypedIdDefaults(Template.String)]

namespace WithGlobalDefault.Library;

[StronglyTypedId]
public partial struct UserId { }

[StronglyTypedId]
public partial struct CommentId { }
