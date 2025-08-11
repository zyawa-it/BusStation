using System;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма для добавления и редактирования водителей
/// </summary>
public class DriverEditForm : Form
{
    private TextBox _txtFullName;
    private TextBox _txtLicenseNumber;
    private Button _btnSave;
    private Button _btnCancel;
    private Driver _driver;
    private bool _isEditMode;

    public DriverEditForm(Driver driver)
    {
        _driver = driver;
        _isEditMode = driver != null;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.Text = _isEditMode ? "Редактирование водителя" : "Добавление водителя";
        this.Size = new System.Drawing.Size(400, 200);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // ФИО водителя
        this.Controls.Add(new Label { Text = "ФИО водителя:", Location = new System.Drawing.Point(20, 20) });
        _txtFullName = new TextBox
        {
            Location = new System.Drawing.Point(20, 40),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtFullName);

        // Номер водительского удостоверения
        this.Controls.Add(new Label { Text = "Номер водительского удостоверения:", Location = new System.Drawing.Point(20, 70) });
        _txtLicenseNumber = new TextBox
        {
            Location = new System.Drawing.Point(20, 90),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtLicenseNumber);

        // Кнопки
        _btnSave = new Button
        {
            Text = "Сохранить",
            Location = new System.Drawing.Point(200, 120),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.OK
        };
        _btnSave.Click += BtnSave_Click;
        this.Controls.Add(_btnSave);

        _btnCancel = new Button
        {
            Text = "Отмена",
            Location = new System.Drawing.Point(285, 120),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.Cancel
        };
        this.Controls.Add(_btnCancel);

        this.AcceptButton = _btnSave;
        this.CancelButton = _btnCancel;
    }

    private void LoadData()
    {
        if (_isEditMode && _driver != null)
        {
            _txtFullName.Text = _driver.FullName;
            _txtLicenseNumber.Text = _driver.LicenseNumber;
        }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            try
            {
                if (_isEditMode)
                {
                    // Режим редактирования
                    _driver.FullName = _txtFullName.Text.Trim();
                    _driver.LicenseNumber = _txtLicenseNumber.Text.Trim();
                    DatabaseHelper.UpdateDriver(_driver);
                }
                else
                {
                    // Режим добавления
                    var newDriver = new Driver
                    {
                        FullName = _txtFullName.Text.Trim(),
                        LicenseNumber = _txtLicenseNumber.Text.Trim()
                    };
                    DatabaseHelper.AddDriver(newDriver);
                }

                MessageBox.Show(
                    _isEditMode ? "Водитель успешно обновлен." : "Водитель успешно добавлен.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None; // Предотвращаем закрытие формы
            }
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
            MessageBox.Show("Введите ФИО водителя.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtFullName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtLicenseNumber.Text))
        {
            MessageBox.Show("Введите номер водительского удостоверения.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtLicenseNumber.Focus();
            return false;
        }

        return true;
    }
} 