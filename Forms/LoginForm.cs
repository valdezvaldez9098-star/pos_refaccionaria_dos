using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        public event EventHandler LoginSuccessful;

        public LoginForm(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Autenticando...";

            try
            {
                var result = await _authService.LoginAsync(txtUsuario.Text, txtPassword.Text);

                if (result.Success)
                {
                    LoginSuccessful?.Invoke(this, EventArgs.Empty);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show($"Error de autenticación: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}