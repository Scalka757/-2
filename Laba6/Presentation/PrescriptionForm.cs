using BusinessObjects;
using static Presentation.UiHelper;

namespace Presentation;

public class PrescriptionForm : Form
{
    private readonly ComboBox cbType = Combo(130, 15, 250);
    private readonly Label lb1 = Lbl("", 15, 55), lb2 = Lbl("", 15, 90);
    private readonly TextBox tb1 = Txt(130, 52, 250), tb2 = Txt(130, 87, 250);
    private readonly NumericUpDown num = new() { Left = 130, Top = 122, Width = 80, Minimum = 1, Maximum = 365, Value = 1 };
    private readonly Label lbNum = Lbl("", 15, 125);

    public Prescription Result { get; private set; }

    public PrescriptionForm()
    {
        Text = "Новое назначение";
        ClientSize = new Size(400, 215);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;

        cbType.Items.AddRange(new object[]
        {
            "Инъекция", "Таблетки", "Диагностика (анализ, УЗИ, КТ, ФГС…)", "Профилактика (массаж, ЛФК…)"
        });
        cbType.SelectedIndexChanged += (_, _) => UpdateFields();

        var ok = Btn("Назначить", 170, 170, 100);
        var cancel = Btn("Отмена", 280, 170, 100, DialogResult.Cancel);
        ok.Click += OnOk;
        Controls.AddRange(new Control[] { Lbl("Тип назначения", 15, 15), cbType, lb1, tb1, lb2, tb2, lbNum, num, ok, cancel });
        CancelButton = cancel;
        cbType.SelectedIndex = 0;
    }

    private void UpdateFields()
    {
        tb1.Text = tb2.Text = "";
        bool med = cbType.SelectedIndex <= 1;
        lb2.Visible = tb2.Visible = cbType.SelectedIndex == 1;
        lbNum.Visible = num.Visible = med;
        switch (cbType.SelectedIndex)
        {
            case 0: lb1.Text = "Препарат"; lbNum.Text = "Кол-во инъекций"; break;
            case 1: lb1.Text = "Препарат"; lb2.Text = "Дозировка"; lbNum.Text = "Дней приема"; break;
            case 2: lb1.Text = "Обследование"; break;
            case 3: lb1.Text = "Процедура"; break;
        }
    }

    private void OnOk(object sender, EventArgs e)
    {
        Prescription p = cbType.SelectedIndex switch
        {
            0 => new Injection { Drug = tb1.Text.Trim(), Count = (int)num.Value },
            1 => new Tablet { Drug = tb1.Text.Trim(), Dosage = tb2.Text.Trim(), Days = (int)num.Value },
            2 => new DiagnosticProcedure { ProcedureName = tb1.Text.Trim() },
            _ => new PreventiveProcedure { ProcedureName = tb1.Text.Trim() }
        };
        if (!p.IsValid) { Error(p.GetErrors()); return; }
        Result = p;
        DialogResult = DialogResult.OK;
    }
}
