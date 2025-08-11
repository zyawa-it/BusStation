using System;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма для добавления и редактирования маршрутов
/// </summary>
public class RouteEditForm : Form
{
    private TextBox _txtDepartureCity;
    private TextBox _txtArrivalCity;
    private NumericUpDown _numBasePrice;
    private Button _btnSave;
    private Button _btnCancel;
    private Route _route;
    private bool _isEditMode;

    public RouteEditForm(Route route)
    {
        _route = route;
        _isEditMode = route != null;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.Text = _isEditMode ? "Редактирование маршрута" : "Добавление маршрута";
        this.Size = new System.Drawing.Size(400, 250);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Город отправления
        this.Controls.Add(new Label { Text = "Город отправления:", Location = new System.Drawing.Point(20, 20) });
        _txtDepartureCity = new TextBox
        {
            Location = new System.Drawing.Point(20, 40),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtDepartureCity);

        // Город прибытия
        this.Controls.Add(new Label { Text = "Город прибытия:", Location = new System.Drawing.Point(20, 70) });
        _txtArrivalCity = new TextBox
        {
            Location = new System.Drawing.Point(20, 90),
            Size = new System.Drawing.Size(340, 20)
        };
        this.Controls.Add(_txtArrivalCity);

        // Базовая цена
        this.Controls.Add(new Label { Text = "Базовая цена:", Location = new System.Drawing.Point(20, 120) });
        _numBasePrice = new NumericUpDown
        {
            Location = new System.Drawing.Point(20, 140),
            Size = new System.Drawing.Size(340, 20),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 10000,
            Value = 100
        };
        this.Controls.Add(_numBasePrice);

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
        if (_isEditMode && _route != null)
        {
            _txtDepartureCity.Text = _route.DepartureCity;
            _txtArrivalCity.Text = _route.ArrivalCity;
            _numBasePrice.Value = _route.BasePrice;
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
                    _route.DepartureCity = _txtDepartureCity.Text.Trim();
                    _route.ArrivalCity = _txtArrivalCity.Text.Trim();
                    _route.BasePrice = _numBasePrice.Value;
                    DatabaseHelper.UpdateRoute(_route);
                }
                else
                {
                    // Режим добавления
                    var newRoute = new Route
                    {
                        DepartureCity = _txtDepartureCity.Text.Trim(),
                        ArrivalCity = _txtArrivalCity.Text.Trim(),
                        BasePrice = _numBasePrice.Value
                    };
                    DatabaseHelper.AddRoute(newRoute);
                }

                MessageBox.Show(
                    _isEditMode ? "Маршрут успешно обновлен." : "Маршрут успешно добавлен.",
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
        if (string.IsNullOrWhiteSpace(_txtDepartureCity.Text))
        {
            MessageBox.Show("Введите город отправления.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtDepartureCity.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtArrivalCity.Text))
        {
            MessageBox.Show("Введите город прибытия.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtArrivalCity.Focus();
            return false;
        }

        if (_txtDepartureCity.Text.Trim().Equals(_txtArrivalCity.Text.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Город отправления и город прибытия не могут быть одинаковыми.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtArrivalCity.Focus();
            return false;
        }

        if (_numBasePrice.Value <= 0)
        {
            MessageBox.Show("Базовая цена должна быть больше нуля.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numBasePrice.Focus();
            return false;
        }

        return true;
    }
} 