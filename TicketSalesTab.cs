using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка продажи билетов для кассиров
/// </summary>
public class TicketSalesTab : TabPage
{
    private TextBox _txtDepartureCity;
    private TextBox _txtArrivalCity;
    private DateTimePicker _dtpDate;
    private Button _btnSearch;
    private DataGridView _dgvTrips;
    private FlowLayoutPanel _flpBusScheme;
    private Label _lblSelectedTrip;
    private TripViewModel _selectedTrip;
    private List<TripViewModel> _allTrips;

    public TicketSalesTab()
    {
        this.Text = "Продажа билетов";
        InitializeComponent();
        LoadTrips();
    }

    private void InitializeComponent()
    {
        // Панель поиска
        var searchPanel = new Panel { Dock = DockStyle.Top, Height = 80 };

        searchPanel.Controls.Add(new Label { Text = "Город отправления:", Location = new Point(10, 10) });
        _txtDepartureCity = new TextBox { Location = new Point(10, 30), Size = new Size(150, 20) };
        searchPanel.Controls.Add(_txtDepartureCity);

        searchPanel.Controls.Add(new Label { Text = "Город прибытия:", Location = new Point(170, 10) });
        _txtArrivalCity = new TextBox { Location = new Point(170, 30), Size = new Size(150, 20) };
        searchPanel.Controls.Add(_txtArrivalCity);

        searchPanel.Controls.Add(new Label { Text = "Дата:", Location = new Point(330, 10) });
        _dtpDate = new DateTimePicker { Location = new Point(330, 30), Size = new Size(120, 20), Format = DateTimePickerFormat.Short };
        searchPanel.Controls.Add(_dtpDate);

        _btnSearch = new Button { Text = "Поиск", Location = new Point(460, 28), Size = new Size(80, 25) };
        _btnSearch.Click += BtnSearch_Click;
        searchPanel.Controls.Add(_btnSearch);

        // Таблица рейсов
        _dgvTrips = new DataGridView
        {
            Dock = DockStyle.Left,
            Width = 600,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        _dgvTrips.SelectionChanged += DgvTrips_SelectionChanged;

        // Панель схемы автобуса
        var schemePanel = new Panel { Dock = DockStyle.Fill };
        
        _lblSelectedTrip = new Label 
        { 
            Text = "Выберите рейс для отображения схемы автобуса", 
            Dock = DockStyle.Top, 
            Height = 30,
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
        };
        schemePanel.Controls.Add(_lblSelectedTrip);

        _flpBusScheme = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(10)
        };
        schemePanel.Controls.Add(_flpBusScheme);

        this.Controls.AddRange(new Control[] { searchPanel, _dgvTrips, schemePanel });
    }

    private void LoadTrips()
    {
        try
        {
            _allTrips = DatabaseHelper.GetTripViewModels();
            SetupTripsGrid();
            FilterTrips();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки рейсов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetupTripsGrid()
    {
        _dgvTrips.Columns.Clear();
        _dgvTrips.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50 },
            new DataGridViewTextBoxColumn { Name = "RouteInfo", HeaderText = "Маршрут", Width = 150 },
            new DataGridViewTextBoxColumn { Name = "DepartureTime", HeaderText = "Время отправления", Width = 120 },
            new DataGridViewTextBoxColumn { Name = "AvailableSeats", HeaderText = "Свободных мест", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "BasePrice", HeaderText = "Цена", Width = 80 },
            new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", Width = 80 }
        });
    }

    private void FilterTrips()
    {
        _dgvTrips.Rows.Clear();
        var filteredTrips = _allTrips.Where(trip =>
        {
            var matchesDeparture = string.IsNullOrEmpty(_txtDepartureCity.Text) || 
                                  trip.RouteInfo.ToLower().Contains(_txtDepartureCity.Text.ToLower());
            var matchesArrival = string.IsNullOrEmpty(_txtArrivalCity.Text) || 
                                trip.RouteInfo.ToLower().Contains(_txtArrivalCity.Text.ToLower());
            var matchesDate = trip.DepartureTime.Date == _dtpDate.Value.Date;
            var isActive = trip.Status == "active";

            return matchesDeparture && matchesArrival && matchesDate && isActive;
        }).ToList();

        foreach (var trip in filteredTrips)
        {
            var row = new object[]
            {
                trip.Id,
                trip.RouteInfo,
                trip.DepartureTime.ToString("dd.MM.yyyy HH:mm"),
                trip.AvailableSeats,
                trip.BasePrice.ToString("C2"),
                trip.Status
            };
            _dgvTrips.Rows.Add(row);
        }
    }

    private void BtnSearch_Click(object sender, EventArgs e)
    {
        FilterTrips();
    }

    private void DgvTrips_SelectionChanged(object sender, EventArgs e)
    {
        if (_dgvTrips.SelectedRows.Count > 0)
        {
            var tripId = (int)_dgvTrips.SelectedRows[0].Cells["Id"].Value;
            _selectedTrip = _allTrips.FirstOrDefault(t => t.Id == tripId);
            if (_selectedTrip != null)
            {
                _lblSelectedTrip.Text = $"Рейс: {_selectedTrip.RouteInfo} | Время: {_selectedTrip.DepartureTime:dd.MM.yyyy HH:mm} | Свободных мест: {_selectedTrip.AvailableSeats}";
                GenerateBusScheme();
            }
        }
    }

    private void GenerateBusScheme()
    {
        _flpBusScheme.Controls.Clear();
        
        if (_selectedTrip == null) return;

        try
        {
            var availableSeats = DatabaseHelper.GetAvailableSeats(_selectedTrip.Id);
            var totalSeats = _selectedTrip.TotalSeats;

            // Создаем кнопки для каждого места
            for (int seatNumber = 1; seatNumber <= totalSeats; seatNumber++)
            {
                var isAvailable = availableSeats.Contains(seatNumber);
                var btnSeat = new Button
                {
                    Text = seatNumber.ToString(),
                    Size = new Size(40, 40),
                    Margin = new Padding(2),
                    Tag = seatNumber,
                    BackColor = isAvailable ? Color.LightGreen : Color.LightCoral,
                    Enabled = isAvailable
                };

                if (isAvailable)
                {
                    btnSeat.Click += BtnSeat_Click;
                }

                _flpBusScheme.Controls.Add(btnSeat);

                // Добавляем перенос строки каждые 4 места для лучшего отображения
                if (seatNumber % 4 == 0)
                {
                    _flpBusScheme.Controls.Add(new Label { Text = "", Height = 5 });
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка генерации схемы автобуса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSeat_Click(object sender, EventArgs e)
    {
        if (_selectedTrip == null) return;

        var button = (Button)sender;
        var seatNumber = (int)button.Tag;

        var form = new PassengerInfoForm(_selectedTrip.BasePrice);
        if (form.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var passenger = new Passenger
                {
                    FullName = form.PassengerName,
                    PassportData = form.PassportData
                };

                DatabaseHelper.SellTicket(_selectedTrip.Id, passenger, seatNumber, form.FinalPrice);
                
                MessageBox.Show($"Билет успешно продан! Место: {seatNumber}, Пассажир: {passenger.FullName}", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем данные
                LoadTrips();
                if (_selectedTrip != null)
                {
                    GenerateBusScheme();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка продажи билета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
} 