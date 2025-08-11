using System;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма для добавления и редактирования автобусов
/// </summary>
public class BusEditForm : Form
{
    private TextBox _txtNumber;
    private TextBox _txtModel;
    private NumericUpDown _numSeats;
    private Button _btnSave;
    private Button _btnCancel;
    private Bus _bus;
    private bool _isEditMode;

    public BusEditForm(Bus bus)
    {
        _bus = bus;
        _isEditMode = bus != null;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.Text = _isEditMode ? "Редактирование автобуса" : "Добавление автобуса";
        this.Size = new System.Drawing.Size(400, 250);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Номер автобуса
        this.Controls.Add(new Label { Text = "Номер автобуса:", Location = new System.Drawing.Point(20, 20) });
        _txtNumber = new TextBox
        {
            Location = new System.Drawing.Point(20, 40),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtNumber);

        // Модель
        this.Controls.Add(new Label { Text = "Модель:", Location = new System.Drawing.Point(20, 70) });
        _txtModel = new TextBox
        {
            Location = new System.Drawing.Point(20, 90),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtModel);

        // Количество мест
        this.Controls.Add(new Label { Text = "Количество мест:", Location = new System.Drawing.Point(20, 120) });
        _numSeats = new NumericUpDown
        {
            Location = new System.Drawing.Point(20, 140),
            Size = new System.Drawing.Size(340, 20),
            Minimum = 1,
            Maximum = 100,
            Value = 30
        };
        this.Controls.Add(_numSeats);

        // Кнопки
        _btnSave = new Button
        {
            Text = "Сохранить",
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

    private void LoadData()
    {
        if (_isEditMode && _bus != null)
        {
            _txtNumber.Text = _bus.Number;
            _txtModel.Text = _bus.Model;
            _numSeats.Value = _bus.Seats;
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
                    _bus.Number = _txtNumber.Text.Trim();
                    _bus.Model = _txtModel.Text.Trim();
                    _bus.Seats = (int)_numSeats.Value;
                    DatabaseHelper.UpdateBus(_bus);
                }
                else
                {
                    // Режим добавления
                    var newBus = new Bus
                    {
                        Number = _txtNumber.Text.Trim(),
                        Model = _txtModel.Text.Trim(),
                        Seats = (int)_numSeats.Value
                    };
                    DatabaseHelper.AddBus(newBus);
                }

                MessageBox.Show(
                    _isEditMode ? "Автобус успешно обновлен." : "Автобус успешно добавлен.",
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
        if (string.IsNullOrWhiteSpace(_txtNumber.Text))
        {
            MessageBox.Show("Введите номер автобуса.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtNumber.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtModel.Text))
        {
            MessageBox.Show("Введите модель автобуса.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtModel.Focus();
            return false;
        }

        if (_numSeats.Value <= 0)
        {
            MessageBox.Show("Количество мест должно быть больше нуля.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numSeats.Focus();
            return false;
        }

        return true;
    }
} 