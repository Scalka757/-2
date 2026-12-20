using System.Text.Json;
using System.Text.Json.Serialization;
using BusinessObjects;

namespace DataLayer;

public class HospitalData
{
    public List<Department> Departments { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Nurse> Nurses { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<MedicalRecord> Records { get; set; } = new();
}

public class JsonStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _path;
    public HospitalData Data { get; private set; }

    public JsonStore(string path)
    {
        _path = path;
        Data = Load();
        Normalize();
        if (Data.Departments.Count == 0) Seed();
    }

    private HospitalData Load()
    {
        if (!File.Exists(_path)) return new HospitalData();
        try
        {
            return JsonSerializer.Deserialize<HospitalData>(File.ReadAllText(_path), Options) ?? new HospitalData();
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            BackupBrokenFile();
            return new HospitalData();
        }
    }

    private void BackupBrokenFile()
    {
        try
        {
            var backup = _path + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bak";
            File.Move(_path, backup, overwrite: true);
        }
        catch { }
    }

    private void Normalize()
    {
        Data.Departments ??= new();
        Data.Doctors ??= new();
        Data.Nurses ??= new();
        Data.Patients ??= new();
        Data.Records ??= new();

        Data.Departments.RemoveAll(x => x == null);
        Data.Doctors.RemoveAll(x => x == null);
        Data.Nurses.RemoveAll(x => x == null);
        Data.Patients.RemoveAll(x => x == null);
        Data.Records.RemoveAll(x => x == null);

        foreach (var r in Data.Records)
        {
            r.Journal ??= new();
            r.Treatment ??= new();
            r.Treatment.Prescriptions ??= new();
            r.Treatment.Prescriptions.RemoveAll(p => p == null);
        }
    }

    public void Flush()
    {
        var dir = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        var tmp = _path + ".tmp";
        try
        {
            File.WriteAllText(tmp, JsonSerializer.Serialize(Data, Options));
            File.Move(tmp, _path, overwrite: true);
        }
        finally
        {
            if (File.Exists(tmp))
            {
                try { File.Delete(tmp); } catch { }
            }
        }
    }

    private void Seed()
    {
        var cardio = new Department { Name = "Кардиологическое" };
        var surgery = new Department { Name = "Хирургическое" };
        var neuro = new Department { Name = "Неврологическое" };
        Data.Departments.AddRange(new[] { cardio, surgery, neuro });

        Data.Doctors.AddRange(new[]
        {
            new Doctor { LastName = "Дежурный", FirstName = "Андрей", MiddleName = "Петрович", Specialty = "Терапевт (приёмное отделение)", IsOnDuty = true },
            new Doctor { LastName = "Иванов", FirstName = "Сергей", MiddleName = "Иванович", Specialty = "Кардиолог", DepartmentId = cardio.Id },
            new Doctor { LastName = "Петрова", FirstName = "Ольга", MiddleName = "Николаевна", Specialty = "Кардиолог", DepartmentId = cardio.Id },
            new Doctor { LastName = "Сидоров", FirstName = "Виктор", MiddleName = "Павлович", Specialty = "Хирург", DepartmentId = surgery.Id },
            new Doctor { LastName = "Козлова", FirstName = "Мария", MiddleName = "Алексеевна", Specialty = "Невролог", DepartmentId = neuro.Id },
        });
        Data.Nurses.AddRange(new[]
        {
            new Nurse { LastName = "Смирнова", FirstName = "Анна", MiddleName = "Ивановна", DepartmentId = cardio.Id },
            new Nurse { LastName = "Орлова", FirstName = "Елена", MiddleName = "Сергеевна", DepartmentId = surgery.Id },
            new Nurse { LastName = "Волкова", FirstName = "Наталья", MiddleName = "Дмитриевна", DepartmentId = neuro.Id },
        });
        Flush();
    }
}
