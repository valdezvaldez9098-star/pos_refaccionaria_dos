using System;
using System.Collections.Generic;
using System.Windows.Forms;
using POS_Refaccionaria.Models;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class ProveedorDetalleForm : Form
    {
        private readonly ProveedorService _proveedorService;
        private readonly Proveedor? _proveedor;
        private readonly bool _esNuevo;
        private List<CategoriaProveedor> _categorias = new();

        public ProveedorDetalleForm(Proveedor? proveedor = null)
        {
            InitializeComponent();
            _proveedorService = new ProveedorService();
            _proveedor = proveedor;
            _esNuevo = proveedor == null;

            CargarCategorias();

            if (!_esNuevo && _proveedor != null)
            {
                CargarDatosProveedor();
            }
        }

        private async void CargarCategorias()
        {
            try
            {
                _categorias = await _proveedorService.ObtenerCategoriasProveedorAsync();

                if (_categorias != null && _categorias.Count > 0)
                {
                    cmbCategoria.DataSource = _categorias;
                    cmbCategoria.DisplayMember = "Nombre";
                    cmbCategoria.ValueMember = "IdProveedorCategoria";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando categorías: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosProveedor()
        {
            if (_proveedor == null) return;

            txtNombre.Text = _proveedor.Nombre ?? "";
            txtRFC.Text = _proveedor.Rfc ?? "";
            txtTelefono.Text = _proveedor.Telefono ?? "";
            txtEmail.Text = _proveedor.CorreoElectronico ?? "";
            txtCalle.Text = _proveedor.Calle ?? "";
            txtColonia.Text = _proveedor.Colonia ?? "";
            txtCiudad.Text = _proveedor.Ciudad ?? "";
            txtEstado.Text = _proveedor.Estado ?? "";
            txtCodigoPostal.Text = _proveedor.CodigoPostal ?? "";

            // Buscar y seleccionar la categoría
            if (!string.IsNullOrEmpty(_proveedor.CategoriaNombre) && _categorias.Count > 0)
            {
                var categoriaSeleccionada = _categorias.Find(c =>
                    c.Nombre.Equals(_proveedor.CategoriaNombre, StringComparison.OrdinalIgnoreCase));

                if (categoriaSeleccionada != null)
                {
                    cmbCategoria.SelectedValue = categoriaSeleccionada.IdProveedorCategoria;
                }
            }
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            var proveedor = new Proveedor
            {
                Nombre = txtNombre.Text.Trim(),
                Rfc = txtRFC.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                CorreoElectronico = txtEmail.Text.Trim(),
                Calle = txtCalle.Text.Trim(),
                Colonia = txtColonia.Text.Trim(),
                Ciudad = txtCiudad.Text.Trim(),
                Estado = txtEstado.Text.Trim(),
                CodigoPostal = txtCodigoPostal.Text.Trim(),
                FkProveedorCategoria = cmbCategoria.SelectedValue != null ?
                    Convert.ToInt32(cmbCategoria.SelectedValue) : 1
            };

            try
            {
                if (_esNuevo)
                {
                    var result = await _proveedorService.CrearProveedorAsync(proveedor);
                    if (result.Success)
                    {
                        MessageBox.Show("Proveedor creado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show($"Error al crear proveedor: {result.Error}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (_proveedor != null)
                    {
                        proveedor.IdProveedores = _proveedor.IdProveedores;
                        var result = await _proveedorService.ActualizarProveedorAsync(proveedor.IdProveedores, proveedor);
                        if (result.Success)
                        {
                            MessageBox.Show("Proveedor actualizado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            MessageBox.Show($"Error al actualizar proveedor: {result.Error}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del proveedor es requerido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono es requerido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTelefono.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}