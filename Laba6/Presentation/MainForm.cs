using BusinessObjects;
using ServiceLayer;
using static Presentation.UiHelper;

namespace Presentation;

public class MainForm : Form
{
    private readonly HospitalService _svc;

    private readonly ListBox lbPatients = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly Label lbInfo = new() { Dock = DockStyle.Top, Height = 95, Padding = new Padding(5) };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false
    };
    private readonly TextBox tbJournal = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

    private readonly Button btnAdmit = new() { Text = "Госпитализировать…", AutoSize = true };
    private readonly Button btnAssign = new() { Text = "Направить в отделение…", AutoSize = true };
    private readonly Button btnAdd = new() { Text = "Добавить назначение…", AutoSize = true };
    private readonly Button btnExec = new() { Text = "Выполнить назначение…", AutoSize = true };
    private readonly Button btnDel = new() { Text = "Удалить назначение", AutoSize = true };
    private readonly Button btnDischarge = new() { Text = "Выписать пациента", AutoSize = true };
    private readonly Button btnSummary = new() { Text = "Эпикриз…", AutoSize = true };

    private IList<Patient> _patients = new List<Patient>();
    private Patient CurrentPatient => lbPatients.SelectedIndex >= 0 ? _patients[lbPatients.SelectedIndex] : null;
    private MedicalRecord _record;

    public MainForm()
    {
        Text = "Больница — учёт госпитализации";
        Size = new Size(1100, 650);
        StartPosition = FormStartPosition.CenterScreen;

        var dataPath = Path.Combine(AppContext.BaseDirectory, "hospital.json");
        try { _svc = new HospitalService(dataPath); }
        catch (Exception ex) { Error("Не удалось открыть файл данных: " + ex.Message); Environment.Exit(1); }

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(5) };
        toolbar.Controls.AddRange(new Control[] { btnAdmit, btnAssign, btnAdd, btnExec, btnDel, btnDischarge, btnSummary });

        var left = new GroupBox { Text = "Пациенты", Dock = DockStyle.Left, Width = 280 };
        left.Controls.Add(lbPatients);

        var jGroup = new GroupBox { Text = "Журнал ЭМК (выполненные назначения)", Dock = DockStyle.Bottom, Height = 170 };
        jGroup.Controls.Add(tbJournal);

        var gGroup = new GroupBox { Text = "Лечение (назначения врача)", Dock = DockStyle.Fill };
        gGroup.Controls.Add(grid);

        var right = new Panel { Dock = DockStyle.Fill };
        right.Controls.Add(gGroup);
        right.Controls.Add(jGroup);
        right.Controls.Add(lbInfo);

        Controls.Add(right);
        Controls.Add(left);
        Controls.Add(toolbar);

        lbPatients.SelectedIndexChanged += (_, _) => LoadRecord();
        btnAdmit.Click += OnAdmit;
        btnAssign.Click += OnAssign;
        btnAdd.Click += OnAddPrescription;
        btnExec.Click += OnExecute;
        btnDel.Click += OnDelete;
        btnDischarge.Click += OnDischarge;
        btnSummary.Click += OnSummary;

        RefreshPatients();
    }

    private void RefreshPatients(Guid? select = null)
    {
        _patients = _svc.GetPatients();
        lbPatients.Items.Clear();
        foreach (var p in _patients)
        {
            var active = _svc.GetActiveRecord(p.Id) != null;
            lbPatients.Items.Add($"{p.FullName}  [{(active ? "в стационаре" : "выписан")}]");
        }
        if (_patients.Count > 0)
        {
            int idx = select == null ? 0 : _patients.ToList().FindIndex(p => p.Id == select);
            lbPatients.SelectedIndex = Math.Max(0, idx);
        }
        else LoadRecord();
    }

    private void LoadRecord()
    {
        var p = CurrentPatient;
        _record = p == null ? null : _svc.GetActiveRecord(p.Id) ?? _svc.GetRecords(p.Id).FirstOrDefault();
        RefreshRecord();
    }

    private void RefreshRecord()
    {
        var p = CurrentPatient;
        if (p == null || _record == null)
        {
            lbInfo.Text = "Выберите пациента или госпитализируйте нового.";
            grid.DataSource = null; tbJournal.Text = "";
            SetButtons();
            return;
        }
        var dep = _svc.GetDepartment(_record.DepartmentId);
        var doc = _svc.GetStaff(_record.AttendingDoctorId);
        lbInfo.Text =
            $"Пациент: {p.FullName}, {p.Age} лет, {(p.Gender == Gender.Male ? "муж." : "жен.")}\n" +
            $"Поступил: {_record.AdmissionDate:dd.MM.yyyy HH:mm}    Диагноз: {_record.AdmissionDiagnosis}\n" +
            $"Отделение: {dep?.Name ?? "— не назначено —"}    Лечащий врач: {doc?.FullName ?? "—"}\n" +
            "Статус: " + (_record.IsDischarged ? "выписан " + _record.DischargeDate?.ToString("dd.MM.yyyy") : "на лечении");

        grid.DataSource = _record.Treatment.Prescriptions.Select(x => new
        {
            x.Id,
            Тип = x.KindName,
            Назначение = x.Description,
            Назначено = x.PrescribedAt.ToString("dd.MM.yyyy HH:mm"),
            Статус = x.IsDone ? "выполнено" : "ожидает",
            Исполнитель = x.ExecutorName
        }).ToList();
        if (grid.Columns["Id"] != null) grid.Columns["Id"].Visible = false;
        tbJournal.Text = string.Join(Environment.NewLine, _record.Journal);
        SetButtons();
    }

    private void SetButtons()
    {
        bool has = _record != null;
        bool active = has && !_record.IsDischarged;
        bool assigned = active && _record.AttendingDoctorId != null;
        btnAssign.Enabled = active && !assigned;
        btnAdd.Enabled = assigned;
        btnExec.Enabled = assigned;
        btnDel.Enabled = assigned;
        btnDischarge.Enabled = assigned;
        btnSummary.Enabled = has && _record.IsDischarged;
    }

    private Prescription SelectedPrescription()
    {
        if (_record == null || grid.CurrentRow == null) return null;
        if (grid.CurrentRow.Cells["Id"].Value is not Guid id) return null;
        return _record.Treatment.Prescriptions.FirstOrDefault(x => x.Id == id);
    }

    private void OnAdmit(object s, EventArgs e)
    {
        using var f = new AdmitForm(_svc);
        if (f.ShowDialog(this) == DialogResult.OK) RefreshPatients(f.Patient.Id);
    }

    private void OnAssign(object s, EventArgs e)
    {
        if (_record == null) return;
        using var f = new AssignForm(_svc);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        try { _svc.AssignToDepartment(_record, f.Department, f.Doctor); RefreshRecord(); }
        catch (Exception ex) { Error(ex.Message); }
    }

    private void OnAddPrescription(object s, EventArgs e)
    {
        if (_record == null) return;
        using var f = new PrescriptionForm();
        if (f.ShowDialog(this) != DialogResult.OK) return;
        try { _svc.AddPrescription(_record, f.Result); RefreshRecord(); }
        catch (Exception ex) { Error(ex.Message); }
    }

    private void OnExecute(object s, EventArgs e)
    {
        var p = SelectedPrescription();
        if (p == null) { Info("Выберите назначение в таблице."); return; }
        if (p.IsDone) { Info("Это назначение уже выполнено."); return; }
        using var f = new ExecuteForm(_svc, _record, p);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        try { _svc.ExecutePrescription(_record, p.Id, f.Executor, f.ResultText); RefreshRecord(); }
        catch (Exception ex) { Error(ex.Message); }
    }

    private void OnDelete(object s, EventArgs e)
    {
        var p = SelectedPrescription();
        if (p == null) { Info("Выберите назначение в таблице."); return; }
        if (MessageBox.Show($"Удалить назначение «{p.Description}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { _svc.RemovePrescription(_record, p.Id); RefreshRecord(); }
        catch (Exception ex) { Error(ex.Message); }
    }

    private void OnDischarge(object s, EventArgs e)
    {
        if (_record == null) return;
        if (MessageBox.Show("Выписать пациента из больницы?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _svc.DischargePatient(_record);
            var id = CurrentPatient.Id;
            RefreshPatients(id);
        }
        catch (Exception ex) { Error(ex.Message); return; }
        OnSummary(s, e);
    }

    private void OnSummary(object s, EventArgs e)
    {
        if (_record == null || !_record.IsDischarged) return;
        string text;
        try { text = _svc.GetDischargeSummary(_record); }
        catch (Exception ex) { Error(ex.Message); return; }

        using var f = new Form { Text = "Выписной эпикриз", Size = new Size(720, 560), StartPosition = FormStartPosition.CenterParent };
        var tb = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both,
                               Font = new Font("Consolas", 10), Text = text, WordWrap = false };
        var save = new Button { Text = "Сохранить в файл…", Dock = DockStyle.Bottom, Height = 34 };
        save.Click += (_, _) =>
        {
            using var dlg = new SaveFileDialog { Filter = "Текстовый файл|*.txt", FileName = "epicrisis.txt" };
            if (dlg.ShowDialog(f) != DialogResult.OK) return;
            try
            {
                _svc.ExportSummary(_record, dlg.FileName);
                Info("Эпикриз сохранён:\n" + dlg.FileName);
            }
            catch (Exception ex) { Error("Не удалось сохранить файл: " + ex.Message); }
        };
        f.Controls.Add(tb);
        f.Controls.Add(save);
        f.ShowDialog(this);
    }
}
