using StringVsString;

Console.WriteLine(SameType.WithBoth());
Console.WriteLine(typeof(string) == typeof(String));

Console.WriteLine(Identifiers.GetClassName());
Console.WriteLine(Identifiers.GetMemberName());
Console.WriteLine(Identifiers.GetTypes());

Console.WriteLine(Enum.GetUnderlyingType(typeof(Foo)));
Console.WriteLine(Enum.GetUnderlyingType(typeof(Bar)));

Console.WriteLine(ContextMatters.GetTypes());
Console.WriteLine(new GenericList<int>().GetItemType());

Console.WriteLine(new MyClass().Example(DateTime.Today));
Console.WriteLine(new MyClass<int>().Example(DateTime.Today));

string foo = "Hi there";
var bar = string.Format("{0}, today is {1}.", foo, DateTime.Today.DayOfWeek);
Console.WriteLine(bar);
