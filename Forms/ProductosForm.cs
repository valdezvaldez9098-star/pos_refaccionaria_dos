using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;
using POS_Refaccionaria.Models;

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

        private async void CargarProductos(string? busqueda = null)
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

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarProductos(txtBusqueda.Text);
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            var productoDetalleForm = new ProductoDetalleForm();
            if (productoDetalleForm.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
                if (producto != null)
                {
                    var productoDetalleForm = new ProductoDetalleForm(producto);
                    if (productoDetalleForm.ShowDialog() == DialogResult.OK)
                    {
                        CargarProductos();
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para editar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtBusqueda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                CargarProductos(txtBusqueda.Text);
                e.Handled = true;
            }
        }

        private void DgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            btnEditar.Enabled = dgvProductos.CurrentRow != null;
        }
    }
}