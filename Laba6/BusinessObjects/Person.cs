namespace BusinessObjects;

public abstract class Person : BusinessObject
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";

    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

    protected override void Validate()
    {
        if (string.IsNullOrWhiteSpace(LastName))
            AddRule(new BusinessRule(nameof(LastName), "Фамилия не может быть пустой."));
        if (string.IsNullOrWhiteSpace(FirstName))
            AddRule(new BusinessRule(nameof(FirstName), "Имя не может быть пустым."));
    }

    public override string ToString() => FullName;
}
