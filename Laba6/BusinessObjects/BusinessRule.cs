namespace BusinessObjects;

public class BusinessRule
{
    public string PropertyName { get; }
    public string Error { get; }

    public BusinessRule(string propertyName, string error)
    {
        PropertyName = propertyName;
        Error = error;
    }
}
