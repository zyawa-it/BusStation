using System;
using System.Drawing;
using System.Windows.Forms;

namespace BusStation;

/// <summary>
/// Форма "О программе"
/// </summary>
public class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "О программе";
        this.Size = new System.Drawing.Size(500, 400);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Заголовок
        var lblTitle = new Label
        {
            Text = "АИС Касса автовокзала",
            Font = new Font(Font.FontFamily, 16, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 40
        };
        this.Controls.Add(lblTitle);

        // Информация о программе
        var rtbInfo = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = SystemColors.Control,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10),
            Text = @"Версия: 1.0.0

Описание:
Автоматизированная информационная система для управления кассой автовокзала.

Функциональность:
• Управление справочниками (маршруты, автобусы, водители, кассиры)
• Управление рейсами
• Продажа билетов с выбором мест
• Формирование отчетов
• Система ролей (администратор/кассир)

Технологии:
• C# .NET 8.0
• Windows Forms
• PostgreSQL
• Dapper ORM

Разработчик: Студент
Группа: [Укажите вашу группу]
Дата разработки: " + DateTime.Now.ToString("yyyy")
        };
        this.Controls.Add(rtbInfo);

        // Кнопка закрытия
        var btnClose = new Button
        {
            Text = "Закрыть",
            Size = new System.Drawing.Size(100, 30),
            Location = new System.Drawing.Point(200, 320),
            DialogResult = DialogResult.OK
        };
        this.Controls.Add(btnClose);

        this.AcceptButton = btnClose;
        this.CancelButton = btnClose;
    }
} 