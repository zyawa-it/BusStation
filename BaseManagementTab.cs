using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Базовый класс для вкладок управления справочниками
/// </summary>
/// <typeparam name="T">Тип модели данных</typeparam>
public abstract class BaseManagementTab<T> : TabPage where T : class
{
    protected DataGridView _dataGridView;
    protected Button _btnAdd;
    protected Button _btnEdit;
    protected Button _btnDelete;
    protected Button _btnRefresh;
    protected BindingList<T> _bindingList;

    protected BaseManagementTab(string title)
    {
        this.Text = title;
        InitializeComponent();
        LoadData();
    }

    /// <summary>
    /// Инициализация компонентов интерфейса
    /// </summary>
    private void InitializeComponent()
    {
        // Настройка DataGridView
        _dataGridView = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };

        // Панель с кнопками
        var buttonPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };

        _btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Left, Width = 100 };
        _btnEdit = new Button { Text = "Редактировать", Dock = DockStyle.Left, Width = 100 };
        _btnDelete = new Button { Text = "Удалить", Dock = DockStyle.Left, Width = 100 };
        _btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Right, Width = 100 };

        // Привязка событий
        _btnAdd.Click += (s, e) => OnAdd();
        _btnEdit.Click += (s, e) => OnEdit();
        _btnDelete.Click += (s, e) => OnDelete();
        _btnRefresh.Click += (s, e) => LoadData();

        // Добавление кнопок на панель
        buttonPanel.Controls.AddRange(new Control[] { _btnAdd, _btnEdit, _btnDelete, _btnRefresh });

        // Добавление элементов управления на форму
        this.Controls.AddRange(new Control[] { _dataGridView, buttonPanel });
    }

    /// <summary>
    /// Загрузка данных из базы
    /// </summary>
    protected virtual void LoadData()
    {
        try
        {
            var data = GetData();
            _bindingList = new BindingList<T>(data);
            _dataGridView.DataSource = _bindingList;
            SetupColumns();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Получение данных из базы (абстрактный метод)
    /// </summary>
    protected abstract System.Collections.Generic.List<T> GetData();

    /// <summary>
    /// Настройка колонок DataGridView (абстрактный метод)
    /// </summary>
    protected abstract void SetupColumns();

    /// <summary>
    /// Обработка добавления записи (абстрактный метод)
    /// </summary>
    protected abstract void OnAdd();

    /// <summary>
    /// Обработка редактирования записи (абстрактный метод)
    /// </summary>
    protected abstract void OnEdit();

    /// <summary>
    /// Обработка удаления записи (абстрактный метод)
    /// </summary>
    protected abstract void OnDelete();

    /// <summary>
    /// Получение выбранной записи
    /// </summary>
    protected T GetSelectedItem()
    {
        if (_dataGridView.SelectedRows.Count > 0)
        {
            return (T)_dataGridView.SelectedRows[0].DataBoundItem;
        }
        return null;
    }

    /// <summary>
    /// Проверка наличия выбранной записи
    /// </summary>
    protected bool HasSelectedItem()
    {
        return _dataGridView.SelectedRows.Count > 0;
    }
} 