using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Вкладка управления водителями
/// </summary>
public class DriverManagementTab : BaseManagementTab<Driver>
{
    public DriverManagementTab() : base("Управление водителями")
    {
    }

    protected override List<Driver> GetData()
    {
        return DatabaseHelper.GetDrivers();
    }

    protected override void SetupColumns()
    {
        _dataGridView.Columns["Id"].HeaderText = "ID";
        _dataGridView.Columns["Id"].Width = 50;
        _dataGridView.Columns["FullName"].HeaderText = "ФИО водителя";
        _dataGridView.Columns["LicenseNumber"].HeaderText = "Номер водительского удостоверения";
    }

    protected override void OnAdd()
    {
        var form = new DriverEditForm(null);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadData();
        }
    }

    protected override void OnEdit()
    {
        var selectedDriver = GetSelectedItem();
        if (selectedDriver != null)
        {
            var form = new DriverEditForm(selectedDriver);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите водителя для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnDelete()
    {
        var selectedDriver = GetSelectedItem();
        if (selectedDriver != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить водителя: {selectedDriver.FullName}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteDriver(selectedDriver.Id);
                    LoadData();
                    MessageBox.Show("Водитель успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления водителя: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите водителя для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
} 