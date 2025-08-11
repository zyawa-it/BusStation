using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма для добавления и редактирования рейсов
/// </summary>
public class TripEditForm : Form
{
    private ComboBox _cmbRoute;
    private ComboBox _cmbBus;
    private ComboBox _cmbDriver;
    private DateTimePicker _dtpDepartureTime;
    private ComboBox _cmbStatus;
    private Button _btnSave;
    private Button _btnCancel;
    private Trip _trip;
    private bool _isEditMode;

    // Списки для ComboBox
    private List<Route> _routes;
    private List<Bus> _buses;
    private List<Driver> _drivers;

    public TripEditForm(Trip trip)
    {
        _trip = trip;
        _isEditMode = trip != null;
        LoadComboBoxData();
        InitializeComponent();
        LoadData();
    }

    private void LoadComboBoxData()
    {
        try
        {
            _routes = DatabaseHelper.GetRoutes();
            _buses = DatabaseHelper.GetBuses();
            _drivers = DatabaseHelper.GetDrivers();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void InitializeComponent()
    {
        this.Text = _isEditMode ? "Редактирование рейса" : "Добавление рейса";
        this.Size = new System.Drawing.Size(450, 350);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Маршрут
        this.Controls.Add(new Label { Text = "Маршрут:", Location = new System.Drawing.Point(20, 20) });
        _cmbRoute = new ComboBox
        {
            Location = new System.Drawing.Point(20, 40),
            Size = new System.Drawing.Size(400, 20),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        LoadRoutesComboBox();
        this.Controls.Add(_cmbRoute);

        // Автобус
        this.Controls.Add(new Label { Text = "Автобус:", Location = new System.Drawing.Point(20, 70) });
        _cmbBus = new ComboBox
        {
            Location = new System.Drawing.Point(20, 90),
            Size = new System.Drawing.Size(400, 20),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        LoadBusesComboBox();
        this.Controls.Add(_cmbBus);

        // Водитель
        this.Controls.Add(new Label { Text = "Водитель:", Location = new System.Drawing.Point(20, 120) });
        _cmbDriver = new ComboBox
        {
            Location = new System.Drawing.Point(20, 140),
            Size = new System.Drawing.Size(400, 20),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        LoadDriversComboBox();
        this.Controls.Add(_cmbDriver);

        // Время отправления
        this.Controls.Add(new Label { Text = "Время отправления:", Location = new System.Drawing.Point(20, 170) });
        _dtpDepartureTime = new DateTimePicker
        {
            Location = new System.Drawing.Point(20, 190),
            Size = new System.Drawing.Size(400, 20),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm",
            ShowUpDown = true
        };
        this.Controls.Add(_dtpDepartureTime);

        // Статус
        this.Controls.Add(new Label { Text = "Статус:", Location = new System.Drawing.Point(20, 220) });
        _cmbStatus = new ComboBox
        {
            Location = new System.Drawing.Point(20, 240),
            Size = new System.Drawing.Size(400, 20),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbStatus.Items.AddRange(new object[] { "active", "canceled", "completed" });
        _cmbStatus.SelectedIndex = 0; // По умолчанию "active"
        this.Controls.Add(_cmbStatus);

        // Кнопки
        _btnSave = new Button
        {
            Text = "Сохранить",
            Location = new System.Drawing.Point(250, 270),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.OK
        };
        _btnSave.Click += BtnSave_Click;
        this.Controls.Add(_btnSave);

        _btnCancel = new Button
        {
            Text = "Отмена",
            Location = new System.Drawing.Point(345, 270),
            Size = new System.Drawing.Size(75, 30),
            DialogResult = DialogResult.Cancel
        };
        this.Controls.Add(_btnCancel);

        this.AcceptButton = _btnSave;
        this.CancelButton = _btnCancel;
    }

    private void LoadRoutesComboBox()
    {
        _cmbRoute.Items.Clear();
        foreach (var route in _routes)
        {
            _cmbRoute.Items.Add($"{route.DepartureCity} - {route.ArrivalCity} (ID: {route.Id})");
        }
        if (_cmbRoute.Items.Count > 0)
            _cmbRoute.SelectedIndex = 0;
    }

    private void LoadBusesComboBox()
    {
        _cmbBus.Items.Clear();
        foreach (var bus in _buses)
        {
            _cmbBus.Items.Add($"{bus.Number} ({bus.Model}) - {bus.Seats} мест (ID: {bus.Id})");
        }
        if (_cmbBus.Items.Count > 0)
            _cmbBus.SelectedIndex = 0;
    }

    private void LoadDriversComboBox()
    {
        _cmbDriver.Items.Clear();
        foreach (var driver in _drivers)
        {
            _cmbDriver.Items.Add($"{driver.FullName} - {driver.LicenseNumber} (ID: {driver.Id})");
        }
        if (_cmbDriver.Items.Count > 0)
            _cmbDriver.SelectedIndex = 0;
    }

    private void LoadData()
    {
        if (_isEditMode && _trip != null)
        {
            // Устанавливаем время отправления
            _dtpDepartureTime.Value = _trip.DepartureTime;

            // Устанавливаем статус
            switch (_trip.Status)
            {
                case "active":
                    _cmbStatus.SelectedIndex = 0;
                    break;
                case "canceled":
                    _cmbStatus.SelectedIndex = 1;
                    break;
                case "completed":
                    _cmbStatus.SelectedIndex = 2;
                    break;
            }

            // Устанавливаем маршрут
            for (int i = 0; i < _cmbRoute.Items.Count; i++)
            {
                if (_cmbRoute.Items[i].ToString().Contains($"(ID: {_trip.RouteId})"))
                {
                    _cmbRoute.SelectedIndex = i;
                    break;
                }
            }

            // Устанавливаем автобус
            for (int i = 0; i < _cmbBus.Items.Count; i++)
            {
                if (_cmbBus.Items[i].ToString().Contains($"(ID: {_trip.BusId})"))
                {
                    _cmbBus.SelectedIndex = i;
                    break;
                }
            }

            // Устанавливаем водителя
            for (int i = 0; i < _cmbDriver.Items.Count; i++)
            {
                if (_cmbDriver.Items[i].ToString().Contains($"(ID: {_trip.DriverId})"))
                {
                    _cmbDriver.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            try
            {
                // Извлекаем ID из выбранных элементов
                var routeId = ExtractIdFromComboBoxItem(_cmbRoute.SelectedItem.ToString());
                var busId = ExtractIdFromComboBoxItem(_cmbBus.SelectedItem.ToString());
                var driverId = ExtractIdFromComboBoxItem(_cmbDriver.SelectedItem.ToString());
                var status = _cmbStatus.SelectedItem.ToString();

                if (_isEditMode)
                {
                    // Режим редактирования
                    _trip.RouteId = routeId;
                    _trip.BusId = busId;
                    _trip.DriverId = driverId;
                    _trip.DepartureTime = _dtpDepartureTime.Value;
                    _trip.Status = status;
                    DatabaseHelper.UpdateTrip(_trip);
                }
                else
                {
                    // Режим добавления
                    var newTrip = new Trip
                    {
                        RouteId = routeId,
                        BusId = busId,
                        DriverId = driverId,
                        DepartureTime = _dtpDepartureTime.Value,
                        Status = status
                    };
                    DatabaseHelper.AddTrip(newTrip);
                }

                MessageBox.Show(
                    _isEditMode ? "Рейс успешно обновлен." : "Рейс успешно добавлен.",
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

    private int ExtractIdFromComboBoxItem(string itemText)
    {
        // Извлекаем ID из строки вида "Текст (ID: 123)"
        var startIndex = itemText.LastIndexOf("(ID: ") + 4;
        var endIndex = itemText.LastIndexOf(")");
        var idString = itemText.Substring(startIndex, endIndex - startIndex);
        return int.Parse(idString);
    }

    private bool ValidateInput()
    {
        if (_cmbRoute.SelectedIndex == -1)
        {
            MessageBox.Show("Выберите маршрут.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cmbRoute.Focus();
            return false;
        }

        if (_cmbBus.SelectedIndex == -1)
        {
            MessageBox.Show("Выберите автобус.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cmbBus.Focus();
            return false;
        }

        if (_cmbDriver.SelectedIndex == -1)
        {
            MessageBox.Show("Выберите водителя.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cmbDriver.Focus();
            return false;
        }

        if (_dtpDepartureTime.Value <= DateTime.Now)
        {
            MessageBox.Show("Время отправления должно быть в будущем.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dtpDepartureTime.Focus();
            return false;
        }

        return true;
    }
} 