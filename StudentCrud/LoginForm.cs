using Microsoft.Data.SqlClient;
using StudentCrud.Data;

namespace StudentCrud.Forms;

public sealed class LoginForm : Form
{
    private readonly UserRepository _users;
    private readonly Label lblUsername = new();
    private readonly TextBox txtUsername = new();
    private readonly Label lblPassword = new();
    private readonly TextBox txtPassword = new();
    private readonly Button btnLogin = new();

    public string LoggedInUsername { get; private set; } = string.Empty;

    public LoginForm(UserRepository users)
    {
        _users = users;
        Text = "Login";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(360, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        lblUsername.Name = nameof(lblUsername);
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(32, 32);
        lblUsername.Text = "Username";

        txtUsername.Name = nameof(txtUsername);
        txtUsername.Location = new Point(32, 56);
        txtUsername.Size = new Size(296, 27);
        txtUsername.MaxLength = 50;

        lblPassword.Name = nameof(lblPassword);
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(32, 96);
        lblPassword.Text = "Password";

        txtPassword.Name = nameof(txtPassword);
        txtPassword.Location = new Point(32, 120);
        txtPassword.Size = new Size(296, 27);
        txtPassword.UseSystemPasswordChar = true;

        btnLogin.Name = nameof(btnLogin);
        btnLogin.Location = new Point(130, 166);
        btnLogin.Size = new Size(100, 32);
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += Login;

        Controls.AddRange([lblUsername, txtUsername, lblPassword, txtPassword, btnLogin]);
        AcceptButton = btnLogin;
    }

    private void Login(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;
        if (username.Length == 0 || password.Length == 0)
        {
            MessageBox.Show(this, "Enter your username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (!_users.Authenticate(username, password))
            {
                TryLog("WARNING", $"Login failed for username '{username}'.");
                txtPassword.Clear();
                MessageBox.Show(this, "The username or password is incorrect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            LoggedInUsername = username;
            txtPassword.Clear();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException)
        {
            TryLog("ERROR", $"Login database operation failed for username '{username}'.");
            MessageBox.Show(this, "Unable to connect to the login database. Check the connection and try again.", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (InvalidDataException)
        {
            TryLog("ERROR", $"Stored account data is invalid for username '{username}'.");
            MessageBox.Show(this, "The stored account data is invalid. Contact the database administrator.", "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void TryLog(string level, string message)
    {
        try
        {
            AppLogger.Log(level, message);
        }
        catch (IOException)
        {
            MessageBox.Show(this, "The login event could not be written to the application log.", "Logging error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(this, "You do not have permission to write the application log.", "Logging error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
