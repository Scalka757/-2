using BusinessObjects;

namespace DataLayer;

public interface IDao<T> where T : BusinessObject
{
    IEnumerable<T> GetAll();
    T GetById(Guid id);
    void Save(T item);
    void Delete(Guid id);
}

public interface IPatientDao : IDao<Patient> { }
public interface IDepartmentDao : IDao<Department> { }
public interface IStaffDao
{
    IEnumerable<Doctor> GetDoctors();
    IEnumerable<Nurse> GetNurses();
    Staff GetById(Guid id);
    void Save(Staff staff);
}
public interface IMedicalRecordDao : IDao<MedicalRecord>
{
    IEnumerable<MedicalRecord> GetByPatient(Guid patientId);
}
