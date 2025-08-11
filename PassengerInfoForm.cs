using System;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма для ввода информации о пассажире при продаже билета
/// </summary>
public class PassengerInfoForm : Form
{
    private TextBox _txtFullName;
    private TextBox _txtPassportData;
    private NumericUpDown _numPrice;
    private Button _btnSave;
    private Button _btnCancel;
    
    public string PassengerName { get; private set; }
    public string PassportData { get; private set; }
    public decimal FinalPrice { get; private set; }

    public PassengerInfoForm(decimal basePrice)
    {
        InitializeComponent();
        _numPrice.Value = basePrice;
    }

    private void InitializeComponent()
    {
        this.Text = "Информация о пассажире";
        this.Size = new System.Drawing.Size(400, 250);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // ФИО пассажира
        this.Controls.Add(new Label { Text = "ФИО пассажира:", Location = new System.Drawing.Point(20, 20) });
        _txtFullName = new TextBox
        {
            Location = new System.Drawing.Point(20, 40),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtFullName);

        // Паспортные данные
        this.Controls.Add(new Label { Text = "Паспортные данные:", Location = new System.Drawing.Point(20, 70) });
        _txtPassportData = new TextBox
        {
            Location = new System.Drawing.Point(20, 90),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtPassportData);

        // Цена билета
        this.Controls.Add(new Label { Text = "Цена билета:", Location = new System.Drawing.Point(20, 120) });
        _numPrice = new NumericUpDown
        {
            Location = new System.Drawing.Point(20, 140),
            Size = new System.Drawing.Size(340, 20),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 10000
        };
        this.Controls.Add(_numPrice);

        // Кнопки
        _btnSave = new Button
        {
            Text = "Продать билет",
            Location = new System.Drawing.Point(200, 170),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.OK
        };
        _btnSave.Click += BtnSave_Click;
        this.Controls.Add(_btnSave);

        _btnCancel = new Button
        {
            Text = "Отмена",
            Location = new System.Drawing.Point(285, 170),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.Cancel
        };
        this.Controls.Add(_btnCancel);

        this.AcceptButton = _btnSave;
        this.CancelButton = _btnCancel;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            PassengerName = _txtFullName.Text.Trim();
            PassportData = _txtPassportData.Text.Trim();
            FinalPrice = _numPrice.Value;
        }
        else
        {
            this.DialogResult = DialogResult.None; // Предотвращаем закрытие формы
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(_txtFullName.Text))
        {
            MessageBox.Show("Введите ФИО пассажира.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtFullName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtPassportData.Text))
        {
            MessageBox.Show("Введите паспортные данные.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPassportData.Focus();
            return false;
        }

        if (_numPrice.Value <= 0)
        {
            MessageBox.Show("Цена билета должна быть больше нуля.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numPrice.Focus();
            return false;
        }

        return true;
    }
} 