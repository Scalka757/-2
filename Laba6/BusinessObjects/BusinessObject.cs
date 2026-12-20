using System.Text.Json.Serialization;

namespace BusinessObjects;

public abstract class BusinessObject
{
    private readonly List<BusinessRule> _brokenRules = new();

    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonIgnore]
    public IReadOnlyList<BusinessRule> BrokenRules => _brokenRules;

    protected void AddRule(BusinessRule rule) => _brokenRules.Add(rule);

    protected abstract void Validate();

    [JsonIgnore]
    public bool IsValid
    {
        get
        {
            _brokenRules.Clear();
            Validate();
            return _brokenRules.Count == 0;
        }
    }

    public string GetErrors()
    {
        _ = IsValid;
        return string.Join(Environment.NewLine, _brokenRules.Select(r => "• " + r.Error));
    }
}
