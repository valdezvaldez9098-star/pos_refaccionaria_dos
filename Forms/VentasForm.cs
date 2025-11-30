using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using POS_Refaccionaria.Models;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class VentasForm : Form
    {
        private readonly Usuario _currentUser;
        private readonly VentaService _ventaService;
        private readonly ProductoService _productoService;
        private readonly ClienteService _clienteService;
        private BindingList<VentaItem> _itemsVenta;
        private decimal _subTotal = 0;
        private decimal _impuestos = 0;
        private decimal _total = 0;

        public VentasForm(Usuario currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _ventaService = new VentaService();
            _productoService = new ProductoService();
            _clienteService = new ClienteService();
            _itemsVenta = new BindingList<VentaItem>();

            InitializeData();
        }

        private void InitializeData()
        {
            dgvItemsVenta.DataSource = _itemsVenta;
            txtEmpleado.Text = _currentUser.NombreCompleto;
            txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            // Configurar columnas del grid
            dgvItemsVenta.Columns.Clear();
            dgvItemsVenta.AutoGenerateColumns = false;

            dgvItemsVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductoNombre",
                HeaderText = "Producto",
                Width = 200
            });
            dgvItemsVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CantidadProductos",
                HeaderText = "Cantidad",
                Width = 80
            });
            dgvItemsVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PrecioUnitario",
                HeaderText = "Precio Unitario",
                Width = 100
            });
            dgvItemsVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ImporteTotal",
                HeaderText = "Importe Total",
                Width = 100
            });
        }

        private async void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoProducto.Text))
            {
                MessageBox.Show("Ingrese un código de producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = await _productoService.ObtenerProductosAsync(txtCodigoProducto.Text);

            if (result.Success && result.Data.Count > 0)
            {
                var producto = result.Data[0];
                txtProducto.Text = producto.Nombre;
                txtPrecio.Text = producto.PrecioVenta.ToString("C2");
                txtStock.Text = producto.StockActual.ToString();

                if (producto.StockActual <= 0)
                {
                    MessageBox.Show("Producto sin stock disponible", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnAgregar.Enabled = false;
                }
                else
                {
                    btnAgregar.Enabled = true;
                    numCantidad.Maximum = producto.StockActual;
                    numCantidad.Value = 1;
                }
            }
            else
            {
                MessageBox.Show("Producto no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimpiarCamposProducto();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProducto.Text) || numCantidad.Value <= 0)
            {
                MessageBox.Show("Seleccione un producto y cantidad válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var item = new VentaItem
            {
                FkProductos = ObtenerIdProductoSeleccionado(),
                CantidadProductos = (int)numCantidad.Value,
                PrecioUnitario = decimal.Parse(txtPrecio.Text.Replace("$", "").Replace(",", "")),
                ProductoNombre = txtProducto.Text,
                CodigoBarras = txtCodigoProducto.Text
            };
            item.ImporteTotal = item.CantidadProductos * item.PrecioUnitario;

            _itemsVenta.Add(item);
            CalcularTotales();
            LimpiarCamposProducto();
            txtCodigoProducto.Focus();
        }

        private int ObtenerIdProductoSeleccionado()
        {
            // En una implementación real, esto vendría de la búsqueda anterior
            return 1; // Placeholder
        }

        private void CalcularTotales()
        {
            _subTotal = 0;
            foreach (var item in _itemsVenta)
            {
                _subTotal += item.ImporteTotal;
            }

            _impuestos = _subTotal * 0.16m; // 16% IVA
            _total = _subTotal + _impuestos;

            lblSubTotal.Text = _subTotal.ToString("C2");
            lblImpuestos.Text = _impuestos.ToString("C2");
            lblTotal.Text = _total.ToString("C2");
        }

        private void LimpiarCamposProducto()
        {
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            numCantidad.Value = 0;
            btnAgregar.Enabled = false;
        }

        private void btnEliminarItem_Click(object sender, EventArgs e)
        {
            if (dgvItemsVenta.CurrentRow != null)
            {
                _itemsVenta.RemoveAt(dgvItemsVenta.CurrentRow.Index);
                CalcularTotales();
            }
        }

        private async void btnProcesarVenta_Click(object sender, EventArgs e)
        {
            if (_itemsVenta.Count == 0)
            {
                MessageBox.Show("Agregue productos a la venta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var ventaRequest = new VentaRequest
            {
                SubTotal = _subTotal,
                Impuestos = _impuestos,
                TotalNeto = _total,
                Descuentos = 0,
                EfectivoRecibido = _total, // Por defecto
                Cambio = 0,
                FkEmpleados = _currentUser.FkEmpleado,
                Items = new List<VentaItem>(_itemsVenta)
            };

            try
            {
                var result = await _ventaService.ProcesarVentaAsync(ventaRequest);

                if (result.Success)
                {
                    MessageBox.Show($"Venta procesada exitosamente\nFolio: {result.Data.folio}\nTotal: {result.Data.total_neto:C2}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarVenta();
                }
                else
                {
                    MessageBox.Show($"Error al procesar venta: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarVenta()
        {
            _itemsVenta.Clear();
            CalcularTotales();
            txtCodigoProducto.Clear();
            LimpiarCamposProducto();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCodigoProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnBuscarProducto_Click(sender, e);
                e.Handled = true;
            }
        }
    }
}