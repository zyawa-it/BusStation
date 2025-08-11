using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка управления рейсами
/// </summary>
public class TripManagementTab : BaseManagementTab<TripViewModel>
{
    public TripManagementTab() : base("Управление рейсами")
    {
    }

    protected override List<TripViewModel> GetData()
    {
        return DatabaseHelper.GetTripViewModels();
    }

    protected override void SetupColumns()
    {
        _dataGridView.Columns["Id"].HeaderText = "ID";
        _dataGridView.Columns["Id"].Width = 50;
        _dataGridView.Columns["RouteInfo"].HeaderText = "Маршрут";
        _dataGridView.Columns["BusInfo"].HeaderText = "Автобус";
        _dataGridView.Columns["DriverInfo"].HeaderText = "Водитель";
        _dataGridView.Columns["DepartureTime"].HeaderText = "Время отправления";
        _dataGridView.Columns["DepartureTime"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        _dataGridView.Columns["Status"].HeaderText = "Статус";
        _dataGridView.Columns["AvailableSeats"].HeaderText = "Свободных мест";
        _dataGridView.Columns["BasePrice"].HeaderText = "Базовая цена";
        _dataGridView.Columns["BasePrice"].DefaultCellStyle.Format = "C2";
        
        // Скрываем технические колонки
        _dataGridView.Columns["TotalSeats"].Visible = false;
        _dataGridView.Columns["SoldSeats"].Visible = false;
    }

    protected override void OnAdd()
    {
        var form = new TripEditForm(null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData();
        }
    }

    protected override void OnEdit()
    {
        var selectedTrip = GetSelectedItem();
        if (selectedTrip != null)
        {
            // Получаем полный объект Trip для редактирования
            var trips = DatabaseHelper.GetTrips();
            var trip = trips.Find(t => t.Id == selectedTrip.Id);
            
            if (trip != null)
            {
                var form = new TripEditForm(trip);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите рейс для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnDelete()
    {
        var selectedTrip = GetSelectedItem();
        if (selectedTrip != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить рейс: {selectedTrip.RouteInfo} от {selectedTrip.DepartureTime:dd.MM.yyyy HH:mm}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteTrip(selectedTrip.Id);
                    LoadData();
                    MessageBox.Show("Рейс успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления рейса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите рейс для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
} 