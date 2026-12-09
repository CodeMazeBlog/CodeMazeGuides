namespace FlatteningNestedCollectionInCSharp.Models;

public record OrgUnit(string Name, IEnumerable<OrgUnit> SubUnits);
