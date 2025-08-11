using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка управления маршрутами
/// </summary>
public class RouteManagementTab : BaseManagementTab<Route>
{
    public RouteManagementTab() : base("Управление маршрутами")
    {
    }

    protected override List<Route> GetData()
    {
        return DatabaseHelper.GetRoutes();
    }

    protected override void SetupColumns()
    {
        _dataGridView.Columns["Id"].HeaderText = "ID";
        _dataGridView.Columns["Id"].Width = 50;
        _dataGridView.Columns["DepartureCity"].HeaderText = "Город отправления";
        _dataGridView.Columns["ArrivalCity"].HeaderText = "Город прибытия";
        _dataGridView.Columns["BasePrice"].HeaderText = "Базовая цена";
        _dataGridView.Columns["BasePrice"].DefaultCellStyle.Format = "C2";
    }

    protected override void OnAdd()
    {
        var form = new RouteEditForm(null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData();
        }
    }

    protected override void OnEdit()
    {
        var selectedRoute = GetSelectedItem();
        if (selectedRoute != null)
        {
            var form = new RouteEditForm(selectedRoute);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите маршрут для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnDelete()
    {
        var selectedRoute = GetSelectedItem();
        if (selectedRoute != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить маршрут: {selectedRoute.DepartureCity} - {selectedRoute.ArrivalCity}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteRoute(selectedRoute.Id);
                    LoadData();
                    MessageBox.Show("Маршрут успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления маршрута: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите маршрут для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
} 