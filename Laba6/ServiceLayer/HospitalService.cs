using BusinessObjects;
using DataLayer;

namespace ServiceLayer;

public class HospitalService
{
    private readonly IPatientDao _patients;
    private readonly IDepartmentDao _departments;
    private readonly IStaffDao _staff;
    private readonly IMedicalRecordDao _records;

    public HospitalService(string dataFilePath)
    {
        var store = new JsonStore(dataFilePath);
        _patients = new PatientDao(store);
        _departments = new DepartmentDao(store);
        _staff = new StaffDao(store);
        _records = new MedicalRecordDao(store);
    }

    public IList<Department> GetDepartments() => _departments.GetAll().ToList();
    public Department GetDepartment(Guid? id) => id == null ? null : _departments.GetById(id.Value);
    public IList<Doctor> GetDutyDoctors() => _staff.GetDoctors().Where(d => d.IsOnDuty).ToList();
    public IList<Doctor> GetDoctors(Guid departmentId) =>
        _staff.GetDoctors().Where(d => d.DepartmentId == departmentId).ToList();
    public IList<Nurse> GetNurses(Guid? departmentId = null) =>
        _staff.GetNurses().Where(n => departmentId == null || n.DepartmentId == departmentId).ToList();
    public Staff GetStaff(Guid? id) => id == null ? null : _staff.GetById(id.Value);

    public IList<Patient> GetPatients() => _patients.GetAll().OrderBy(p => p.FullName).ToList();
    public Patient GetPatient(Guid id) => _patients.GetById(id);

    public MedicalRecord GetActiveRecord(Guid patientId) =>
        _records.GetByPatient(patientId).FirstOrDefault(r => !r.IsDischarged);

    public IList<MedicalRecord> GetRecords(Guid patientId) =>
        _records.GetByPatient(patientId).OrderByDescending(r => r.AdmissionDate).ToList();

    public MedicalRecord AdmitPatient(Patient patient, Doctor dutyDoctor, string initialExam, string diagnosis)
    {
        if (patient == null) throw new ArgumentException("Не указаны данные пациента.");
        if (dutyDoctor == null) throw new InvalidOperationException("Не выбран дежурный врач.");
        if (!patient.IsValid) throw new ArgumentException(patient.GetErrors());
        if (_patients.GetById(patient.Id) != null && GetActiveRecord(patient.Id) != null)
            throw new InvalidOperationException("Пациент уже госпитализирован.");

        var record = new MedicalRecord
        {
            PatientId = patient.Id,
            DutyDoctorId = dutyDoctor.Id,
            InitialExamination = initialExam,
            AdmissionDiagnosis = diagnosis
        };
        if (!record.IsValid) throw new ArgumentException(record.GetErrors());

        _patients.Save(patient);
        _records.Save(record);
        return record;
    }

    public void AssignToDepartment(MedicalRecord record, Department department, Doctor attending)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        if (department == null) throw new ArgumentException("Не выбрано отделение.");
        if (attending == null) throw new ArgumentException("Не выбран лечащий врач.");
        if (record.IsDischarged) throw new InvalidOperationException("Пациент уже выписан.");
        if (attending.DepartmentId != department.Id)
            throw new InvalidOperationException("Врач не работает в выбранном отделении.");
        record.DepartmentId = department.Id;
        record.AttendingDoctorId = attending.Id;
        _records.Save(record);
    }

    public void AddPrescription(MedicalRecord record, Prescription prescription)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        if (prescription == null) throw new ArgumentException("Не указано назначение.");
        record.AddPrescription(prescription);
        _records.Save(record);
    }

    public void RemovePrescription(MedicalRecord record, Guid prescriptionId)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        var p = record.Treatment.Prescriptions.FirstOrDefault(x => x.Id == prescriptionId);
        if (p == null) return;
        if (p.IsDone) throw new InvalidOperationException("Выполненное назначение удалить нельзя.");
        record.Treatment.Prescriptions.Remove(p);
        _records.Save(record);
    }

    public void ExecutePrescription(MedicalRecord record, Guid prescriptionId, Staff executor, string result)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        if (executor == null) throw new InvalidOperationException("Не выбран исполнитель назначения.");
        if (record.IsDischarged) throw new InvalidOperationException("Пациент уже выписан.");
        record.ExecutePrescription(prescriptionId, executor, result);
        _records.Save(record);
    }

    public string DischargePatient(MedicalRecord record)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        record.Discharge();
        _records.Save(record);
        return GetDischargeSummary(record);
    }

    public string GetDischargeSummary(MedicalRecord record)
    {
        if (record == null) throw new ArgumentException("Не выбрана история болезни пациента.");
        var patient = _patients.GetById(record.PatientId);
        var dep = _departments.GetById(record.DepartmentId ?? Guid.Empty);
        var doc = _staff.GetById(record.AttendingDoctorId ?? Guid.Empty) as Doctor;
        return DischargeSummary.Build(patient, record, dep, doc);
    }

    public void ExportSummary(MedicalRecord record, string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("Не указан путь для сохранения файла.");
        File.WriteAllText(filePath, GetDischargeSummary(record), System.Text.Encoding.UTF8);
    }
}
