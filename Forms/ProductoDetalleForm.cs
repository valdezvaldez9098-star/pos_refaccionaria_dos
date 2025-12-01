using System;
using System.Collections.Generic;
using System.Windows.Forms;
using POS_Refaccionaria.Models;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class ProductoDetalleForm : Form
    {
        private readonly ProductoService _productoService;
        private readonly Producto? _producto;
        private readonly bool _esNuevo;
        private List<dynamic>? _marcas;
        private List<dynamic>? _categorias;
        private List<dynamic>? _unidadesMedida;

        public ProductoDetalleForm(Producto? producto = null)
        {
            InitializeComponent();
            _productoService = new ProductoService();
            _producto = producto;
            _esNuevo = producto == null;

            CargarDatosMaestros();

            if (!_esNuevo && _producto != null)
            {
                CargarDatosProducto();
            }
        }

        private async void CargarDatosMaestros()
        {
            try
            {
                // Cargar marcas
                var resultMarcas = await _productoService.ObtenerMarcasAsync();
                if (resultMarcas.Success)
                {
                    _marcas = resultMarcas.Data;
                    cmbMarca.DataSource = _marcas;
                    cmbMarca.DisplayMember = "nombre_marca";
                    cmbMarca.ValueMember = "id_marcas";
                }

                // Cargar categorías
                var resultCategorias = await _productoService.ObtenerCategoriasAsync();
                if (resultCategorias.Success)
                {
                    _categorias = resultCategorias.Data;
                    cmbCategoria.DataSource = _categorias;
                    cmbCategoria.DisplayMember = "nombre";
                    cmbCategoria.ValueMember = "id_categorias";
                }

                // Cargar unidades de medida
                var resultUnidades = await _productoService.ObtenerUnidadesMedidaAsync();
                if (resultUnidades.Success)
                {
                    _unidadesMedida = resultUnidades.Data;
                    cmbUnidadMedida.DataSource = _unidadesMedida;
                    cmbUnidadMedida.DisplayMember = "nombre_unidad_medida";
                    cmbUnidadMedida.ValueMember = "id_unidades_medida";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando datos maestros: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosProducto()
        {
            if (_producto == null) return;

            txtNombre.Text = _producto.Nombre ?? "";
            txtCodigoBarras.Text = _producto.CodigoBarras ?? "";
            numPrecioCompra.Value = _producto.PrecioCompra;
            numPrecioVenta.Value = _producto.PrecioVenta;
            numStockMinimo.Value = _producto.StockMinimo;
            numStockMaximo.Value = _producto.StockMaximo;
            numStockActual.Value = _producto.StockActual;
            txtDescripcion.Text = _producto.Descripcion ?? "";

            // Seleccionar valores en combos
            if (_marcas != null && !string.IsNullOrEmpty(_producto.MarcaNombre))
            {
                foreach (dynamic marca in _marcas)
                {
                    if (marca.nombre_marca == _producto.MarcaNombre)
                    {
                        cmbMarca.SelectedValue = marca.id_marcas;
                        break;
                    }
                }
            }

            if (_categorias != null && !string.IsNullOrEmpty(_producto.CategoriaNombre))
            {
                foreach (dynamic categoria in _categorias)
                {
                    if (categoria.nombre == _producto.CategoriaNombre)
                    {
                        cmbCategoria.SelectedValue = categoria.id_categorias;
                        break;
                    }
                }
            }

            if (_unidadesMedida != null && !string.IsNullOrEmpty(_producto.UnidadMedida))
            {
                foreach (dynamic unidad in _unidadesMedida)
                {
                    if (unidad.nombre_unidad_medida == _producto.UnidadMedida)
                    {
                        cmbUnidadMedida.SelectedValue = unidad.id_unidades_medida;
                        break;
                    }
                }
            }
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            var producto = new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                CodigoBarras = txtCodigoBarras.Text.Trim(),
                PrecioCompra = numPrecioCompra.Value,
                PrecioVenta = numPrecioVenta.Value,
                StockMinimo = (int)numStockMinimo.Value,
                StockMaximo = (int)numStockMaximo.Value,
                StockActual = (int)numStockActual.Value,
                Descripcion = txtDescripcion.Text.Trim(),
                FkMarca = cmbMarca.SelectedValue != null ? Convert.ToInt32(cmbMarca.SelectedValue) : 0,
                FkCategoria = cmbCategoria.SelectedValue != null ? Convert.ToInt32(cmbCategoria.SelectedValue) : 0,
                FkUnidadMedida = cmbUnidadMedida.SelectedValue != null ? Convert.ToInt32(cmbUnidadMedida.SelectedValue) : 0
            };

            try
            {
                if (_esNuevo)
                {
                    var result = await _productoService.CrearProductoAsync(producto);
                    if (result.Success)
                    {
                        MessageBox.Show("Producto creado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show($"Error al crear producto: {result.Error}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (_producto != null)
                    {
                        producto.IdProductos = _producto.IdProductos;
                        var result = await _productoService.ActualizarProductoAsync(producto.IdProductos, producto);
                        if (result.Success)
                        {
                            MessageBox.Show("Producto actualizado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            MessageBox.Show($"Error al actualizar producto: {result.Error}", "Error",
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
                MessageBox.Show("El nombre del producto es requerido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return false;
            }

            if (numPrecioVenta.Value <= 0)
            {
                MessageBox.Show("El precio de venta debe ser mayor a 0", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                numPrecioVenta.Focus();
                return false;
            }

            if (numStockMinimo.Value > numStockMaximo.Value)
            {
                MessageBox.Show("El stock mínimo no puede ser mayor al stock máximo", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                numStockMinimo.Focus();
                return false;
            }

            if (numStockActual.Value < 0)
            {
                MessageBox.Show("El stock actual no puede ser negativo", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                numStockActual.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void NumPrecioCompra_ValueChanged(object sender, EventArgs e)
        {
            // Sugerir precio de venta si está vacío (precio compra * 1.3)
            if (numPrecioVenta.Value == 0 && numPrecioCompra.Value > 0)
            {
                numPrecioVenta.Value = numPrecioCompra.Value * 1.3m;
            }
        }
    }
}