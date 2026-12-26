using StronglyTypedIds;

namespace WithEfCoreTemplate.Library;

[StronglyTypedId(Template.Guid, "guid-efcore")]
public partial struct UserId { }

[StronglyTypedId(Template.Guid, "guid-efcore")]
public partial struct CommentId { }
