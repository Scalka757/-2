using System.Text.Json.Serialization;

namespace BusinessObjects;

public enum PrescriptionKind { Medication, Diagnostic, Preventive }

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Injection), "injection")]
[JsonDerivedType(typeof(Tablet), "tablet")]
[JsonDerivedType(typeof(DiagnosticProcedure), "diagnostic")]
[JsonDerivedType(typeof(PreventiveProcedure), "preventive")]
public abstract class Prescription : BusinessObject
{
    public DateTime PrescribedAt { get; set; } = DateTime.Now;
    public bool IsDone { get; set; }
    public DateTime? DoneAt { get; set; }
    public Guid? ExecutorId { get; set; }
    public string ExecutorName { get; set; } = "";
    public string Result { get; set; } = "";

    [JsonIgnore] public abstract PrescriptionKind Kind { get; }
    [JsonIgnore] public abstract string KindName { get; }
    [JsonIgnore] public abstract string Description { get; }

    [JsonIgnore] public bool ExecutedByNurse => Kind == PrescriptionKind.Medication;

    public void MarkDone(Staff executor, string result = "")
    {
        if (executor == null) throw new InvalidOperationException("Не выбран исполнитель назначения.");
        if (IsDone) throw new InvalidOperationException("Назначение уже выполнено.");
        if (ExecutedByNurse && executor is not Nurse)
            throw new InvalidOperationException("Медикаментозные назначения выполняет медсестра.");
        if (!ExecutedByNurse && executor is not Doctor)
            throw new InvalidOperationException("Данное назначение выполняет врач.");
        IsDone = true;
        DoneAt = DateTime.Now;
        ExecutorId = executor.Id;
        ExecutorName = executor.FullName;
        Result = result ?? "";
    }

    public override string ToString() => $"{KindName}: {Description}";
}

public class Injection : Prescription
{
    public string Drug { get; set; } = "";
    public int Count { get; set; }

    public override PrescriptionKind Kind => PrescriptionKind.Medication;
    public override string KindName => "Инъекция";
    public override string Description => $"{Drug}, {Count} инъекц.";

    protected override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Drug))
            AddRule(new BusinessRule(nameof(Drug), "Укажите препарат."));
        if (Count <= 0)
            AddRule(new BusinessRule(nameof(Count), "Количество инъекций должно быть больше 0."));
    }
}

public class Tablet : Prescription
{
    public string Drug { get; set; } = "";
    public string Dosage { get; set; } = "";
    public int Days { get; set; }

    public override PrescriptionKind Kind => PrescriptionKind.Medication;
    public override string KindName => "Таблетки";
    public override string Description => $"{Drug}, {Dosage}, {Days} дн.";

    protected override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Drug))
            AddRule(new BusinessRule(nameof(Drug), "Укажите препарат."));
        if (string.IsNullOrWhiteSpace(Dosage))
            AddRule(new BusinessRule(nameof(Dosage), "Укажите дозировку."));
        if (Days <= 0)
            AddRule(new BusinessRule(nameof(Days), "Количество дней приема должно быть больше 0."));
    }
}

public class DiagnosticProcedure : Prescription
{
    public string ProcedureName { get; set; } = "";

    public override PrescriptionKind Kind => PrescriptionKind.Diagnostic;
    public override string KindName => "Диагностика";
    public override string Description => ProcedureName;

    protected override void Validate()
    {
        if (string.IsNullOrWhiteSpace(ProcedureName))
            AddRule(new BusinessRule(nameof(ProcedureName), "Укажите вид диагностического обследования."));
    }
}

public class PreventiveProcedure : Prescription
{
    public string ProcedureName { get; set; } = "";

    public override PrescriptionKind Kind => PrescriptionKind.Preventive;
    public override string KindName => "Профилактика";
    public override string Description => ProcedureName;

    protected override void Validate()
    {
        if (string.IsNullOrWhiteSpace(ProcedureName))
            AddRule(new BusinessRule(nameof(ProcedureName), "Укажите вид профилактической процедуры."));
    }
}
