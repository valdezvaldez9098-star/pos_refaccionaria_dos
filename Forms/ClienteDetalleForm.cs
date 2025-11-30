using System;
using System.Windows.Forms;
using POS_Refaccionaria.Models;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class ClienteDetalleForm : Form
    {
        private readonly ClienteService _clienteService;
        private readonly Cliente _cliente;
        private readonly bool _esNuevo;

        public ClienteDetalleForm(Cliente cliente = null)
        {
            InitializeComponent();
            _clienteService = new ClienteService();
            _cliente = cliente;
            _esNuevo = cliente == null;

            if (!_esNuevo)
            {
                CargarDatosCliente();
            }
        }

        private void CargarDatosCliente()
        {
            txtNombre.Text = _cliente.Nombre;
            txtRFC.Text = _cliente.Rfc;
            txtTelefono.Text = _cliente.Telefono;
            txtEmail.Text = _cliente.CorreoElectronico;
            txtCalle.Text = _cliente.Calle;
            txtColonia.Text = _cliente.Colonia;
            txtCiudad.Text = _cliente.Ciudad;
            txtEstado.Text = _cliente.Estado;
            txtCodigoPostal.Text = _cliente.CodigoPostal;
            numLimiteCredito.Value = _cliente.LimiteCredito;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            var cliente = new Cliente
            {
                Nombre = txtNombre.Text,
                Rfc = txtRFC.Text,
                Telefono = txtTelefono.Text,
                CorreoElectronico = txtEmail.Text,
                Calle = txtCalle.Text,
                Colonia = txtColonia.Text,
                Ciudad = txtCiudad.Text,
                Estado = txtEstado.Text,
                CodigoPostal = txtCodigoPostal.Text,
                LimiteCredito = numLimiteCredito.Value
            };

            try
            {
                if (_esNuevo)
                {
                    var result = await _clienteService.CrearClienteAsync(cliente);
                    if (result.Success)
                    {
                        MessageBox.Show("Cliente creado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show($"Error al crear cliente: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    cliente.IdClientes = _cliente.IdClientes;
                    // Aquí iría la llamada para actualizar cliente
                    MessageBox.Show("Funcionalidad de actualización en desarrollo", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono es requerido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefono.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}