namespace BusStation;
using System;
using System.Windows.Forms;

public partial class LoginForm : Form 
{
    private TextBox txtLogin = new TextBox();
    private TextBox txtPassword = new TextBox();
    private Button btnLogin = new Button();
    private Label lblStatus = new Label();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Авторизация";
        this.Size = new System.Drawing.Size(320, 200);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Поле логина
        this.Controls.Add(new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 20) });
        txtLogin.Location = new System.Drawing.Point(20, 40);
        txtLogin.Size = new System.Drawing.Size(260, 20);
        this.Controls.Add(txtLogin);

        // Поле пароля
        this.Controls.Add(new Label { Text = "Пароль:", Location = new System.Drawing.Point(20, 70) });
        txtPassword.Location = new System.Drawing.Point(20, 90);
        txtPassword.Size = new System.Drawing.Size(260, 20);
        txtPassword.PasswordChar = '*';
        this.Controls.Add(txtPassword);

        // Кнопка входа
        btnLogin.Text = "Войти";
        btnLogin.Location = new System.Drawing.Point(100, 130);
        btnLogin.Size = new System.Drawing.Size(100, 30);
        btnLogin.Click += BtnLogin_Click;
        this.Controls.Add(btnLogin);
        this.AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        var (isValid, role) = DatabaseHelper.ValidateUser(txtLogin.Text, txtPassword.Text);

        if (isValid)
        {
            // Передаем роль пользователя в главную форму
            var adminPanel = new AdminPanel(role);
            this.Hide();
            adminPanel.ShowDialog();
            this.Close();
        }
        else
        {
            MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}