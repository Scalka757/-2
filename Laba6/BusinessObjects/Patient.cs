namespace BusinessObjects;

public enum Gender { Male, Female }

public class Patient : Person
{
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-30);
    public Gender Gender { get; set; }
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string PassportNumber { get; set; } = "";

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    protected override void Validate()
    {
        base.Validate();
        if (BirthDate > DateTime.Today)
            AddRule(new BusinessRule(nameof(BirthDate), "Дата рождения не может быть в будущем."));
        if (BirthDate < DateTime.Today.AddYears(-130))
            AddRule(new BusinessRule(nameof(BirthDate), "Некорректная дата рождения."));
        if (string.IsNullOrWhiteSpace(Address))
            AddRule(new BusinessRule(nameof(Address), "Укажите адрес пациента."));
    }
}
