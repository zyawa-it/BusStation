using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка управления автобусами
/// </summary>
public class BusManagementTab : BaseManagementTab<Bus>
{
    public BusManagementTab() : base("Управление автобусами")
    {
    }

    protected override List<Bus> GetData()
    {
        return DatabaseHelper.GetBuses();
    }

    protected override void SetupColumns()
    {
        _dataGridView.Columns["Id"].HeaderText = "ID";
        _dataGridView.Columns["Id"].Width = 50;
        _dataGridView.Columns["Number"].HeaderText = "Номер автобуса";
        _dataGridView.Columns["Model"].HeaderText = "Модель";
        _dataGridView.Columns["Seats"].HeaderText = "Количество мест";
    }

    protected override void OnAdd()
    {
        var form = new BusEditForm(null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData();
        }
    }

    protected override void OnEdit()
    {
        var selectedBus = GetSelectedItem();
        if (selectedBus != null)
        {
            var form = new BusEditForm(selectedBus);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите автобус для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnDelete()
    {
        var selectedBus = GetSelectedItem();
        if (selectedBus != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить автобус: {selectedBus.Number} ({selectedBus.Model})?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteBus(selectedBus.Id);
                    LoadData();
                    MessageBox.Show("Автобус успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления автобуса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите автобус для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
} 