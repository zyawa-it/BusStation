using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка для генерации отчетов
/// </summary>
public class ReportsTab : TabPage
{
    private DateTimePicker _dtpStartDate;
    private DateTimePicker _dtpEndDate;
    private ComboBox _cmbReportType;
    private Button _btnGenerate;
    private DataGridView _dgvReport;
    private RichTextBox _rtbReport;

    public ReportsTab()
    {
        this.Text = "Отчеты";
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        // Панель параметров отчета
        var paramsPanel = new Panel { Dock = DockStyle.Top, Height = 80 };

        paramsPanel.Controls.Add(new Label { Text = "Начальная дата:", Location = new System.Drawing.Point(10, 10) });
        _dtpStartDate = new DateTimePicker 
        { 
            Location = new System.Drawing.Point(10, 30), 
            Size = new System.Drawing.Size(120, 20), 
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Now.AddDays(-30)
        };
        paramsPanel.Controls.Add(_dtpStartDate);

        paramsPanel.Controls.Add(new Label { Text = "Конечная дата:", Location = new System.Drawing.Point(140, 10) });
        _dtpEndDate = new DateTimePicker 
        { 
            Location = new System.Drawing.Point(140, 30), 
            Size = new System.Drawing.Size(120, 20), 
            Format = DateTimePickerFormat.Short,
            Value = DateTime.Now
        };
        paramsPanel.Controls.Add(_dtpEndDate);

        paramsPanel.Controls.Add(new Label { Text = "Тип отчета:", Location = new System.Drawing.Point(270, 10) });
        _cmbReportType = new ComboBox
        {
            Location = new System.Drawing.Point(270, 30),
            Size = new System.Drawing.Size(200, 20),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbReportType.Items.AddRange(new object[]
        {
            "Объем перевозок за период",
            "Качество выполнения расписания",
            "Число выходов автобусов на маршрут"
        });
        _cmbReportType.SelectedIndex = 0;
        paramsPanel.Controls.Add(_cmbReportType);

        _btnGenerate = new Button 
        { 
            Text = "Сформировать отчет", 
            Location = new System.Drawing.Point(480, 28), 
            Size = new System.Drawing.Size(120, 25) 
        };
        _btnGenerate.Click += BtnGenerate_Click;
        paramsPanel.Controls.Add(_btnGenerate);

        // Таблица для отображения результатов
        _dgvReport = new DataGridView
        {
            Dock = DockStyle.Left,
            Width = 400,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Visible = false
        };

        // Текстовое поле для отображения результатов
        _rtbReport = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = new System.Drawing.Font("Consolas", 10)
        };

        this.Controls.AddRange(new Control[] { paramsPanel, _dgvReport, _rtbReport });
    }

    private void BtnGenerate_Click(object sender, EventArgs e)
    {
        if (ValidateInput())
        {
            try
            {
                var startDate = _dtpStartDate.Value.Date;
                var endDate = _dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1); // Конец дня
                var reportType = _cmbReportType.SelectedItem.ToString();

                switch (reportType)
                {
                    case "Объем перевозок за период":
                        GenerateTransportationVolumeReport(startDate, endDate);
                        break;
                    case "Качество выполнения расписания":
                        GenerateScheduleQualityReport(startDate, endDate);
                        break;
                    case "Число выходов автобусов на маршрут":
                        GenerateBusTripsReport(startDate, endDate);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private bool ValidateInput()
    {
        if (_dtpStartDate.Value > _dtpEndDate.Value)
        {
            MessageBox.Show("Начальная дата не может быть позже конечной даты.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dtpStartDate.Focus();
            return false;
        }

        if (_cmbReportType.SelectedIndex == -1)
        {
            MessageBox.Show("Выберите тип отчета.", "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _cmbReportType.Focus();
            return false;
        }

        return true;
    }

    private void GenerateTransportationVolumeReport(DateTime startDate, DateTime endDate)
    {
        var (totalTickets, totalRevenue) = DatabaseHelper.GetTransportationVolumeReport(startDate, endDate);
        
        _dgvReport.Visible = false;
        _rtbReport.Visible = true;
        
        _rtbReport.Clear();
        _rtbReport.AppendText($"ОТЧЕТ: Объем перевозок за период\n");
        _rtbReport.AppendText($"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}\n");
        _rtbReport.AppendText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}\n");
        _rtbReport.AppendText("=".PadRight(50, '=') + "\n\n");
        _rtbReport.AppendText($"Общее количество проданных билетов: {totalTickets}\n");
        _rtbReport.AppendText($"Общая сумма выручки: {totalRevenue:C2}\n");
        
        if (totalTickets > 0)
        {
            var averagePrice = totalRevenue / totalTickets;
            _rtbReport.AppendText($"Средняя цена билета: {averagePrice:C2}\n");
        }
    }

    private void GenerateScheduleQualityReport(DateTime startDate, DateTime endDate)
    {
        var canceledTrips = DatabaseHelper.GetScheduleQualityReport(startDate, endDate);
        
        _dgvReport.Visible = false;
        _rtbReport.Visible = true;
        
        _rtbReport.Clear();
        _rtbReport.AppendText($"ОТЧЕТ: Качество выполнения расписания\n");
        _rtbReport.AppendText($"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}\n");
        _rtbReport.AppendText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}\n");
        _rtbReport.AppendText("=".PadRight(50, '=') + "\n\n");
        _rtbReport.AppendText($"Количество отмененных рейсов: {canceledTrips}\n");
        
        // Получаем общее количество рейсов за период для расчета процента
        var allTrips = DatabaseHelper.GetTripViewModels()
            .Where(t => t.DepartureTime >= startDate && t.DepartureTime <= endDate)
            .Count();
        
        if (allTrips > 0)
        {
            var cancelRate = (double)canceledTrips / allTrips * 100;
            _rtbReport.AppendText($"Общее количество рейсов: {allTrips}\n");
            _rtbReport.AppendText($"Процент отмененных рейсов: {cancelRate:F2}%\n");
            
            if (cancelRate <= 5)
                _rtbReport.AppendText("Оценка качества: ОТЛИЧНО\n");
            else if (cancelRate <= 10)
                _rtbReport.AppendText("Оценка качества: ХОРОШО\n");
            else if (cancelRate <= 20)
                _rtbReport.AppendText("Оценка качества: УДОВЛЕТВОРИТЕЛЬНО\n");
            else
                _rtbReport.AppendText("Оценка качества: НЕУДОВЛЕТВОРИТЕЛЬНО\n");
        }
    }

    private void GenerateBusTripsReport(DateTime startDate, DateTime endDate)
    {
        var reportData = DatabaseHelper.GetBusTripsReport(startDate, endDate);
        
        _dgvReport.Visible = true;
        _rtbReport.Visible = false;
        
        _dgvReport.Columns.Clear();
        _dgvReport.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "RouteName", HeaderText = "Маршрут", Width = 200 },
            new DataGridViewTextBoxColumn { Name = "TripsCount", HeaderText = "Количество рейсов", Width = 150 }
        });
        
        _dgvReport.Rows.Clear();
        
        foreach (dynamic item in reportData)
        {
            var row = new object[]
            {
                item.route_name,
                item.trips_count
            };
            _dgvReport.Rows.Add(row);
        }
        
        // Добавляем итоговую строку
        var totalTrips = reportData.Sum(item => (int)item.trips_count);
        var totalRow = new object[] { "ИТОГО", totalTrips };
        _dgvReport.Rows.Add(totalRow);
        
        // Выделяем итоговую строку
        if (_dgvReport.Rows.Count > 0)
        {
            var lastRow = _dgvReport.Rows[_dgvReport.Rows.Count - 1];
            lastRow.DefaultCellStyle.Font = new System.Drawing.Font(_dgvReport.Font, System.Drawing.FontStyle.Bold);
            lastRow.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
        }
    }
} 