using BusinessObjects;
using ServiceLayer;
using static Presentation.UiHelper;

namespace Presentation;

public class AssignForm : Form
{
    private readonly HospitalService _svc;
    private readonly ComboBox cbDep = Combo(130, 15, 230), cbDoc = Combo(130, 50, 230);

    public Department Department => cbDep.SelectedItem as Department;
    public Doctor Doctor => cbDoc.SelectedItem as Doctor;

    public AssignForm(HospitalService svc)
    {
        _svc = svc;
        Text = "Направление в отделение";
        ClientSize = new Size(385, 125);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;

        cbDep.DataSource = _svc.GetDepartments();
        cbDep.SelectedIndexChanged += (_, _) => LoadDoctors();

        var ok = Btn("Направить", 150, 80, 100);
        var cancel = Btn("Отмена", 260, 80, 100, DialogResult.Cancel);
        ok.Click += OnOk;
        Controls.AddRange(new Control[] { Lbl("Отделение", 15, 15), cbDep, Lbl("Лечащий врач", 15, 50), cbDoc, ok, cancel });
        AcceptButton = ok; CancelButton = cancel;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (cbDep.SelectedIndex < 0 && cbDep.Items.Count > 0) cbDep.SelectedIndex = 0;
        LoadDoctors();
    }

    private void LoadDoctors()
    {
        if (cbDep.SelectedItem is Department d)
            cbDoc.DataSource = _svc.GetDoctors(d.Id).ToList();
        else
            cbDoc.DataSource = new List<Doctor>();
    }

    private void OnOk(object sender, EventArgs e)
    {
        if (Department == null)
        {
            Info("Выберите отделение.");
            return;
        }
        if (Doctor == null)
        {
            Info("В выбранном отделении нет врачей. Выберите другое отделение.");
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
