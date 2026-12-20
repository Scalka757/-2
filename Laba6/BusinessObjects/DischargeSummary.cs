using System.Text;

namespace BusinessObjects;

public class DischargeSummary
{
    public static string Build(Patient patient, MedicalRecord record, Department department, Doctor attending)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        if (!record.IsDischarged) throw new InvalidOperationException("Пациент ещё не выписан.");
        if (patient == null) throw new InvalidOperationException("Пациент не найден в базе данных.");
        var treatment = record.Treatment ?? new Treatment();
        var prescriptions = treatment.Prescriptions ?? new List<Prescription>();
        var dischargeDate = record.DischargeDate ?? DateTime.Now;
        var sb = new StringBuilder();
        sb.AppendLine("ВЫПИСНОЙ ЭПИКРИЗ");
        sb.AppendLine(new string('=', 60));
        sb.AppendLine($"Пациент:            {patient.FullName}");
        sb.AppendLine($"Дата рождения:      {patient.BirthDate:dd.MM.yyyy} ({patient.Age} лет)");
        sb.AppendLine($"Пол:                {(patient.Gender == Gender.Male ? "мужской" : "женский")}");
        sb.AppendLine($"Адрес:              {patient.Address}");
        sb.AppendLine($"Телефон:            {patient.Phone}");
        sb.AppendLine($"Паспорт:            {patient.PassportNumber}");
        sb.AppendLine();
        sb.AppendLine($"Период пребывания:  {record.AdmissionDate:dd.MM.yyyy} – {dischargeDate:dd.MM.yyyy}" +
                      $" ({Math.Max(1, (dischargeDate.Date - record.AdmissionDate.Date).Days + 1)} дн.)");
        sb.AppendLine($"Отделение:          {department?.Name}");
        sb.AppendLine($"Лечащий врач:       {attending?.FullName}");
        sb.AppendLine($"Диагноз при поступлении: {record.AdmissionDiagnosis}");
        sb.AppendLine();
        sb.AppendLine("Выполненные назначения:");
        var done = prescriptions.Where(p => p.IsDone).OrderBy(p => p.DoneAt).ToList();
        if (done.Count == 0) sb.AppendLine("  (нет)");
        int i = 1;
        foreach (var p in done)
            sb.AppendLine($"  {i++}. [{p.DoneAt:dd.MM.yyyy HH:mm}] {p} — {p.ExecutorName}" +
                          (string.IsNullOrWhiteSpace(p.Result) ? "" : $" (результат: {p.Result})"));
        var notDone = prescriptions.Count(p => !p.IsDone);
        if (notDone > 0) sb.AppendLine($"\nНевыполненных назначений: {notDone}");
        sb.AppendLine();
        sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
        return sb.ToString();
    }
}
