using BusinessObjects;
using ServiceLayer;
using static Presentation.UiHelper;

namespace Presentation;

public class ExecuteForm : Form
{
    private readonly ComboBox cbExec = Combo(130, 15, 250);
    private readonly TextBox tbResult = Txt(130, 50, 250, true, 60);
    private readonly bool _executedByNurse;

    public Staff Executor => cbExec.SelectedItem as Staff;
    public string ResultText => tbResult.Text.Trim();

    public ExecuteForm(HospitalService svc, MedicalRecord record, Prescription p)
    {
        Text = "Выполнение назначения";
        ClientSize = new Size(400, 175);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;

        _executedByNurse = p.ExecutedByNurse;
        if (_executedByNurse)
            cbExec.DataSource = svc.GetNurses(record.DepartmentId).Cast<Staff>().ToList();
        else
            cbExec.DataSource = svc.GetDoctors(record.DepartmentId ?? Guid.Empty).Cast<Staff>().ToList();

        var ok = Btn("Выполнено", 170, 130, 100);
        var cancel = Btn("Отмена", 280, 130, 100, DialogResult.Cancel);
        ok.Click += OnOk;
        Controls.AddRange(new Control[]
        {
            Lbl(_executedByNurse ? "Медсестра" : "Врач", 15, 15), cbExec,
            Lbl("Результат /\nкомментарий", 15, 50), tbResult, ok, cancel
        });
        AcceptButton = ok; CancelButton = cancel;
    }

    private void OnOk(object sender, EventArgs e)
    {
        if (Executor == null)
        {
            Info(_executedByNurse
                ? "В отделении нет медсестры, которая может выполнить это назначение."
                : "В отделении нет врача, который может выполнить это назначение.");
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
