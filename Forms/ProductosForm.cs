using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class ProductosForm : Form
    {
        private readonly ProductoService _productoService;

        public ProductosForm()
        {
            InitializeComponent();
            _productoService = new ProductoService();
            CargarProductos();
        }

        private async void CargarProductos(string busqueda = null)
        {
            try
            {
                var result = await _productoService.ObtenerProductosAsync(busqueda);

                if (result.Success)
                {
                    dgvProductos.DataSource = result.Data;
                    lblTotalProductos.Text = $"Total de productos: {result.Data.Count}";
                }
                else
                {
                    MessageBox.Show($"Error al cargar productos: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos(txtBusqueda.Text);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Aquí iría la lógica para abrir un formulario de nuevo producto
            MessageBox.Show("Funcionalidad de nuevo producto en desarrollo", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBusqueda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                CargarProductos(txtBusqueda.Text);
                e.Handled = true;
            }
        }
    }
}