using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;
using POS_Refaccionaria.Models;

namespace POS_Refaccionaria.Forms
{
    public partial class ClientesForm : Form
    {
        private readonly ClienteService _clienteService;

        public ClientesForm()
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            CargarClientes();
        }

        private async void CargarClientes()
        {
            try
            {
                var result = await _clienteService.ObtenerClientesAsync();

                if (result.Success)
                {
                    dgvClientes.DataSource = result.Data;
                    lblTotalClientes.Text = $"Total de clientes: {result.Data.Count}";
                }
                else
                {
                    MessageBox.Show($"Error al cargar clientes: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ MÉTODO AGREGADO
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            var clienteDetalleForm = new ClienteDetalleForm();
            if (clienteDetalleForm.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
            }
        }

        // ✅ MÉTODO AGREGADO
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                var cliente = dgvClientes.CurrentRow.DataBoundItem as Cliente;
                if (cliente != null)
                {
                    var clienteDetalleForm = new ClienteDetalleForm(cliente);
                    if (clienteDetalleForm.ShowDialog() == DialogResult.OK)
                    {
                        CargarClientes();
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para editar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ✅ MÉTODO AGREGADO
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                var cliente = dgvClientes.CurrentRow.DataBoundItem as Cliente;
                if (cliente != null)
                {
                    if (MessageBox.Show($"¿Está seguro de eliminar al cliente {cliente.Nombre}?",
                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            var result = await _clienteService.EliminarClienteAsync(cliente.IdClientes);
                            if (result.Success)
                            {
                                MessageBox.Show("Cliente eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                CargarClientes();
                            }
                            else
                            {
                                MessageBox.Show($"Error al eliminar cliente: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Seleccione un cliente para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ✅ MÉTODO AGREGADO
        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ✅ MÉTODO AGREGADO
        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            btnEditar.Enabled = dgvClientes.CurrentRow != null;
            btnEliminar.Enabled = dgvClientes.CurrentRow != null;
        }
    }
}