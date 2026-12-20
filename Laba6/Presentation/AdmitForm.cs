using BusinessObjects;
using ServiceLayer;
using static Presentation.UiHelper;

namespace Presentation;

public class AdmitForm : Form
{
    private readonly HospitalService _svc;
    private readonly TextBox tbLast = Txt(150, 15, 250), tbFirst = Txt(150, 45, 250), tbMiddle = Txt(150, 75, 250);
    private readonly DateTimePicker dtBirth = new() { Left = 150, Top = 105, Width = 130, Format = DateTimePickerFormat.Short };
    private readonly ComboBox cbGender = Combo(150, 135, 130);
    private readonly TextBox tbAddress = Txt(150, 165, 250), tbPhone = Txt(150, 195, 250), tbPassport = Txt(150, 225, 250);
    private readonly ComboBox cbDuty = Combo(150, 265, 250);
    private readonly TextBox tbExam = Txt(150, 295, 250, true, 60), tbDiag = Txt(150, 365, 250);

    public Patient Patient { get; private set; }
    public MedicalRecord Record { get; private set; }

    public AdmitForm(HospitalService svc)
    {
        _svc = svc;
        Text = "Госпитализация пациента";
        ClientSize = new Size(430, 450);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;

        cbGender.Items.AddRange(new object[] { "Мужской", "Женский" });
        cbGender.SelectedIndex = 0;
        dtBirth.Value = DateTime.Today.AddYears(-30);
        cbDuty.DataSource = _svc.GetDutyDoctors();

        var ok = Btn("Госпитализировать", 150, 405, 150);
        var cancel = Btn("Отмена", 310, 405, 90, DialogResult.Cancel);
        ok.Click += OnOk;

        Controls.AddRange(new Control[]
        {
            Lbl("Фамилия*", 15, 15), tbLast, Lbl("Имя*", 15, 45), tbFirst, Lbl("Отчество", 15, 75), tbMiddle,
            Lbl("Дата рождения", 15, 105), dtBirth, Lbl("Пол", 15, 135), cbGender,
            Lbl("Адрес*", 15, 165), tbAddress, Lbl("Телефон", 15, 195), tbPhone, Lbl("Паспорт", 15, 225), tbPassport,
            Lbl("Дежурный врач", 15, 265), cbDuty,
            Lbl("Первичный осмотр", 15, 295), tbExam, Lbl("Диагноз при\nпоступлении*", 15, 365), tbDiag,
            ok, cancel
        });
        CancelButton = cancel;
    }

    private void OnOk(object sender, EventArgs e)
    {
        if (cbDuty.SelectedItem is not Doctor dutyDoctor)
        {
            Error("Нет доступного дежурного врача. Госпитализация сейчас невозможна.");
            return;
        }
        try
        {
            var patient = new Patient
            {
                LastName = tbLast.Text.Trim(), FirstName = tbFirst.Text.Trim(), MiddleName = tbMiddle.Text.Trim(),
                BirthDate = dtBirth.Value.Date,
                Gender = cbGender.SelectedIndex == 0 ? Gender.Male : Gender.Female,
                Address = tbAddress.Text.Trim(), Phone = tbPhone.Text.Trim(), PassportNumber = tbPassport.Text.Trim()
            };
            var record = _svc.AdmitPatient(patient, dutyDoctor, tbExam.Text.Trim(), tbDiag.Text.Trim());
            Patient = patient;
            Record = record;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Error(ex.Message); }
    }
}
