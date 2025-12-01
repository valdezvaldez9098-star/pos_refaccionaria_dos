using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Forms
{
    public partial class ProveedoresForm : Form
    {
        private readonly ProveedorService _proveedorService;

        public ProveedoresForm()
        {
            InitializeComponent();
            _proveedorService = new ProveedorService();
            CargarProveedores();
        }

        private async void CargarProveedores(string? busqueda = null)
        {
            try
            {
                var result = await _proveedorService.ObtenerProveedoresAsync(busqueda);

                if (result.Success)
                {
                    dgvProveedores.DataSource = result.Data;
                    lblTotalProveedores.Text = $"Total de proveedores: {result.Data.Count}";
                }
                else
                {
                    MessageBox.Show($"Error al cargar proveedores: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarProveedores(txtBusqueda.Text);
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            var proveedorDetalleForm = new ProveedorDetalleForm();
            if (proveedorDetalleForm.ShowDialog() == DialogResult.OK)
            {
                CargarProveedores();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow != null)
            {
                var proveedor = dgvProveedores.CurrentRow.DataBoundItem as Proveedor;
                if (proveedor != null)
                {
                    var proveedorDetalleForm = new ProveedorDetalleForm(proveedor);
                    if (proveedorDetalleForm.ShowDialog() == DialogResult.OK)
                    {
                        CargarProveedores();
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para editar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow != null)
            {
                var proveedor = dgvProveedores.CurrentRow.DataBoundItem as Proveedor;
                if (proveedor != null)
                {
                    if (MessageBox.Show($"¿Está seguro de eliminar al proveedor {proveedor.Nombre}?",
                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            var result = await _proveedorService.EliminarProveedorAsync(proveedor.IdProveedores);
                            if (result.Success)
                            {
                                MessageBox.Show("Proveedor eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                CargarProveedores();
                            }
                            else
                            {
                                MessageBox.Show($"Error al eliminar proveedor: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                CargarProveedores(txtBusqueda.Text);
                e.Handled = true;
            }
        }

        private void DgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            btnEditar.Enabled = dgvProveedores.CurrentRow != null;
            btnEliminar.Enabled = dgvProveedores.CurrentRow != null;
        }
    }
}