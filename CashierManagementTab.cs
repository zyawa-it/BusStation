using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace BusStation;

public partial class CashierManagementTab : TabPage
{
    private DataGridView _dgvCashiers;
    private Button _btnAddCashier;
    private Button _btnDeleteCashier;
    private Button _btnRefresh;
    private BindingList<User> _cashiersBindingList;

    public CashierManagementTab()
    {
        this.Text = "Управление кассирами";
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        _dgvCashiers = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        
        var buttonPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };

        _btnAddCashier = new Button { Text = "Добавить", Dock = DockStyle.Left, Width = 100 };
        _btnDeleteCashier = new Button { Text = "Удалить", Dock = DockStyle.Left, Width = 100 };
        _btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Right, Width = 100 };
        
        _btnAddCashier.Click += (s, e) => AddCashier();
        _btnDeleteCashier.Click += (s, e) => DeleteCashier();
        _btnRefresh.Click += (s, e) => LoadData();

        buttonPanel.Controls.AddRange(new Control[] { _btnAddCashier, _btnDeleteCashier, _btnRefresh });
        this.Controls.AddRange(new Control[] { _dgvCashiers, buttonPanel });
    }

    private void LoadData()
    {
        try
        {
            var cashiers = DatabaseHelper.GetCashiers();
            _cashiersBindingList = new BindingList<User>(cashiers);
            _dgvCashiers.DataSource = _cashiersBindingList;
            
            // Настройка отображения колонок
            _dgvCashiers.Columns["Id"].HeaderText = "ID";
            _dgvCashiers.Columns["Login"].HeaderText = "Логин";
            _dgvCashiers.Columns["Full_Name"].HeaderText = "Полное имя";
            _dgvCashiers.Columns["Role"].Visible = false; // Роль и так понятна
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки кассиров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddCashier()
    {
        // Здесь нужна форма для добавления нового кассира
        MessageBox.Show("Форма добавления кассира еще не реализована.");
        // Примерный вызов:
        // var form = new AddCashierForm();
        // if (form.ShowDialog() == DialogResult.OK)
        // {
        //     LoadData(); // Обновляем данные
        // }
    }

    private void DeleteCashier()
    {
        if (_dgvCashiers.SelectedRows.Count > 0)
        {
            var selectedUser = (User)_dgvCashiers.SelectedRows[0].DataBoundItem;
            var result = MessageBox.Show($"Вы уверены, что хотите удалить кассира: {selectedUser.FullName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteUser(selectedUser.Id);
                    LoadData(); // Обновляем данные в таблице
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else
        {
             MessageBox.Show("Выберите кассира для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    }