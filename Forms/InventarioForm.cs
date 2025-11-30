using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class InventarioForm : Form
    {
        private readonly InventarioService _inventarioService;

        public InventarioForm()
        {
            InitializeComponent();
            _inventarioService = new InventarioService();
            CargarStockBajo();
        }

        private async void CargarStockBajo()
        {
            try
            {
                var result = await _inventarioService.ObtenerProductosStockBajoAsync();

                if (result.Success)
                {
                    dgvStockBajo.DataSource = result.Data;
                    lblAlertas.Text = $"Productos con stock bajo: {result.Data.Count}";
                }
                else
                {
                    MessageBox.Show($"Error al cargar stock bajo: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoProducto.Text))
            {
                MessageBox.Show("Ingrese un código de producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var result = await _inventarioService.ObtenerStockProductoAsync(txtCodigoProducto.Text);

                if (result.Success)
                {
                    txtProductoStock.Text = result.Data.ProductoNombre;
                    txtStockActual.Text = result.Data.StockActual.ToString();
                    txtStockMinimo.Text = result.Data.StockMinimo.ToString();
                    numAjusteStock.Value = result.Data.StockActual;
                }
                else
                {
                    MessageBox.Show("Producto no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LimpiarCamposStock();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAjustarStock_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductoStock.Text))
            {
                MessageBox.Show("Primero busque un producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numAjusteStock.Value < 0)
            {
                MessageBox.Show("El stock no puede ser negativo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var result = await _inventarioService.AjustarStockAsync(
                    txtCodigoProducto.Text,
                    (int)numAjusteStock.Value,
                    txtMotivoAjuste.Text
                );

                if (result.Success)
                {
                    MessageBox.Show("Stock ajustado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCamposStock();
                    CargarStockBajo();
                }
                else
                {
                    MessageBox.Show($"Error al ajustar stock: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposStock()
        {
            txtProductoStock.Clear();
            txtStockActual.Clear();
            txtStockMinimo.Clear();
            numAjusteStock.Value = 0;
            txtMotivoAjuste.Clear();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}