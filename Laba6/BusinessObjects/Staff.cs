namespace BusinessObjects;

public abstract class Staff : Person
{
    public abstract string Role { get; }
}

public class Doctor : Staff
{
    public string Specialty { get; set; } = "";
    public Guid? DepartmentId { get; set; }
    public bool IsOnDuty { get; set; }
    public override string Role => "Врач";

    protected override void Validate()
    {
        base.Validate();
        if (string.IsNullOrWhiteSpace(Specialty))
            AddRule(new BusinessRule(nameof(Specialty), "Укажите специальность врача."));
    }

    public override string ToString() => $"{FullName} ({Specialty})";
}

public class Nurse : Staff
{
    public Guid? DepartmentId { get; set; }
    public override string Role => "Медсестра";
    public override string ToString() => $"{FullName} (медсестра)";
}
