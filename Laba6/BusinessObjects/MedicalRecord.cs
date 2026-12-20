namespace BusinessObjects;

public class MedicalRecord : BusinessObject
{
    public Guid PatientId { get; set; }
    public Guid DutyDoctorId { get; set; }
    public DateTime AdmissionDate { get; set; } = DateTime.Now;
    public string AdmissionDiagnosis { get; set; } = "";
    public string InitialExamination { get; set; } = "";

    public Guid? DepartmentId { get; set; }
    public Guid? AttendingDoctorId { get; set; }

    public Treatment Treatment { get; set; } = new();

    public DateTime? DischargeDate { get; set; }
    public bool IsDischarged => DischargeDate.HasValue;

    public List<string> Journal { get; set; } = new();

    protected override void Validate()
    {
        if (PatientId == Guid.Empty)
            AddRule(new BusinessRule(nameof(PatientId), "Не указан пациент."));
        if (string.IsNullOrWhiteSpace(AdmissionDiagnosis))
            AddRule(new BusinessRule(nameof(AdmissionDiagnosis), "Укажите диагноз при поступлении."));
    }

    public void AddPrescription(Prescription p)
    {
        if (p == null) throw new ArgumentException("Не указано назначение.");
        if (IsDischarged) throw new InvalidOperationException("Пациент уже выписан.");
        if (AttendingDoctorId == null) throw new InvalidOperationException("Пациент не направлен в отделение.");
        if (!p.IsValid) throw new ArgumentException(p.GetErrors());
        Treatment.Prescriptions.Add(p);
    }

    public void ExecutePrescription(Guid prescriptionId, Staff executor, string result = "")
    {
        if (executor == null) throw new InvalidOperationException("Не выбран исполнитель назначения.");
        var p = Treatment.Prescriptions.FirstOrDefault(x => x.Id == prescriptionId)
                ?? throw new KeyNotFoundException("Назначение не найдено.");
        p.MarkDone(executor, result);
        Journal.Add($"{p.DoneAt:dd.MM.yyyy HH:mm} — {p} — выполнил(а): {executor.FullName} ({executor.Role})"
                    + (string.IsNullOrWhiteSpace(result) ? "" : $"; результат: {result}"));
    }

    public void Discharge()
    {
        if (IsDischarged) throw new InvalidOperationException("Пациент уже выписан.");
        DischargeDate = DateTime.Now;
    }
}

public class Treatment
{
    public List<Prescription> Prescriptions { get; set; } = new();
}
