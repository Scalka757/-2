using BusinessObjects;

namespace DataLayer;

public class DepartmentDao : IDepartmentDao
{
    private readonly JsonStore _s;
    public DepartmentDao(JsonStore s) => _s = s;
    public IEnumerable<Department> GetAll() => _s.Data.Departments;
    public Department GetById(Guid id) => _s.Data.Departments.FirstOrDefault(d => d.Id == id);
    public void Save(Department d)
    {
        if (GetById(d.Id) == null) _s.Data.Departments.Add(d);
        _s.Flush();
    }
    public void Delete(Guid id) { _s.Data.Departments.RemoveAll(d => d.Id == id); _s.Flush(); }
}

public class PatientDao : IPatientDao
{
    private readonly JsonStore _s;
    public PatientDao(JsonStore s) => _s = s;
    public IEnumerable<Patient> GetAll() => _s.Data.Patients;
    public Patient GetById(Guid id) => _s.Data.Patients.FirstOrDefault(p => p.Id == id);
    public void Save(Patient p)
    {
        if (GetById(p.Id) == null) _s.Data.Patients.Add(p);
        _s.Flush();
    }
    public void Delete(Guid id) { _s.Data.Patients.RemoveAll(p => p.Id == id); _s.Flush(); }
}

public class StaffDao : IStaffDao
{
    private readonly JsonStore _s;
    public StaffDao(JsonStore s) => _s = s;
    public IEnumerable<Doctor> GetDoctors() => _s.Data.Doctors;
    public IEnumerable<Nurse> GetNurses() => _s.Data.Nurses;
    public Staff GetById(Guid id) =>
        (Staff)_s.Data.Doctors.FirstOrDefault(d => d.Id == id) ?? _s.Data.Nurses.FirstOrDefault(n => n.Id == id);
    public void Save(Staff st)
    {
        if (st is Doctor d && _s.Data.Doctors.All(x => x.Id != d.Id)) _s.Data.Doctors.Add(d);
        if (st is Nurse n && _s.Data.Nurses.All(x => x.Id != n.Id)) _s.Data.Nurses.Add(n);
        _s.Flush();
    }
}

public class MedicalRecordDao : IMedicalRecordDao
{
    private readonly JsonStore _s;
    public MedicalRecordDao(JsonStore s) => _s = s;
    public IEnumerable<MedicalRecord> GetAll() => _s.Data.Records;
    public MedicalRecord GetById(Guid id) => _s.Data.Records.FirstOrDefault(r => r.Id == id);
    public IEnumerable<MedicalRecord> GetByPatient(Guid patientId) =>
        _s.Data.Records.Where(r => r.PatientId == patientId);
    public void Save(MedicalRecord r)
    {
        if (GetById(r.Id) == null) _s.Data.Records.Add(r);
        _s.Flush();
    }
    public void Delete(Guid id) { _s.Data.Records.RemoveAll(r => r.Id == id); _s.Flush(); }
}
