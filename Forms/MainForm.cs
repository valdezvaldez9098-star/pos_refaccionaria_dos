using System;
using System.Drawing;
using System.Windows.Forms;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class MainForm : Form
    {
        private readonly AuthService _authService;
        private LoginForm _loginForm;

        public MainForm()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Mostrar formulario de login primero
            ShowLoginForm();
        }

        private void ShowLoginForm()
        {
            _loginForm = new LoginForm(_authService);
            _loginForm.LoginSuccessful += (sender, e) =>
            {
                _loginForm.Hide();
                this.Show();
                UpdateUIForUser();
            };
            _loginForm.Show();
            this.Hide();
        }

        private void UpdateUIForUser()
        {
            lblUsuario.Text = $"Usuario: {_authService.CurrentUser.NombreCompleto}";
            tsStatus.Text = $"Conectado - {_authService.CurrentUser.NombreCompleto}";
        }

        private void BtnVentas_Click(object sender, EventArgs e)
        {
            var ventasForm = new VentasForm(_authService.CurrentUser);
            ventasForm.ShowDialog();
        }

        private void BtnProductos_Click(object sender, EventArgs e)
        {
            var productosForm = new ProductosForm();
            productosForm.ShowDialog();
        }

        private void BtnClientes_Click(object sender, EventArgs e)
        {
            var clientesForm = new ClientesForm();
            clientesForm.ShowDialog();
        }

        private void BtnInventario_Click(object sender, EventArgs e)
        {
            var inventarioForm = new InventarioForm();
            inventarioForm.ShowDialog();
        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
            var reportesForm = new ReportesForm();
            reportesForm.ShowDialog();
        }

        private void BtnProveedores_Click(object sender, EventArgs e)
        {
            var proveedoresForm = new ProveedoresForm();
            proveedoresForm.ShowDialog();
        }

        private void SalirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            this.Hide();
            ShowLoginForm();
        }

        private void AcercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("POS Refaccionaria - Sistema de Punto de Venta\nVersión 1.0\nDesarrollado para refaccionaria de bicicletas",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}