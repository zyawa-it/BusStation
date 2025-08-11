using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BusStation;

public partial class AdminPanel : Form
{
    private TabControl mainTabControl;

    public AdminPanel(string userRole)
    {
        this.Text = $"АИС Касса автовокзала (Роль: {userRole})";
        this.Size = new System.Drawing.Size(1200, 800);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;

        mainTabControl = new TabControl { Dock = DockStyle.Fill };

        // В зависимости от роли, добавляем разные вкладки
        if (userRole == "admin")
        {
            // Вкладки для администратора (диспетчера)
            mainTabControl.TabPages.Add(new RouteManagementTab());
            mainTabControl.TabPages.Add(new BusManagementTab());
            mainTabControl.TabPages.Add(new DriverManagementTab());
            mainTabControl.TabPages.Add(new CashierManagementTab());
            mainTabControl.TabPages.Add(new TripManagementTab());
            mainTabControl.TabPages.Add(new ReportsTab());
        }
        else if (userRole == "cashier")
        {
            // Вкладка для кассира
            mainTabControl.TabPages.Add(new TicketSalesTab());
        }
            
        this.Controls.Add(mainTabControl);
    }
}
