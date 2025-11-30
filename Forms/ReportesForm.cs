using System;
using System.Windows.Forms;
using POS_Refaccionaria.Services;

namespace POS_Refaccionaria.Forms
{
    public partial class ReportesForm : Form
    {
        private readonly ReporteService _reporteService;

        public ReportesForm()
        {
            InitializeComponent();
            _reporteService = new ReporteService();

            // Establecer fechas por defecto (último mes)
            dtpFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Now;
        }

        private async void btnGenerarVentas_Click(object sender, EventArgs e)
        {
            try
            {
                var fechaInicio = dtpFechaInicio.Value.ToString("yyyy-MM-dd");
                var fechaFin = dtpFechaFin.Value.ToString("yyyy-MM-dd");

                var result = await _reporteService.ObtenerVentasPorPeriodoAsync(fechaInicio, fechaFin);

                if (result.Success)
                {
                    var reporte = result.Data;
                    lblTotalVentas.Text = reporte.TotalVentas.ToString();
                    lblTotalIngresos.Text = reporte.TotalIngresos.ToString("C2");
                    lblPromedioVenta.Text = reporte.PromedioVenta.ToString("C2");
                }
                else
                {
                    MessageBox.Show($"Error al generar reporte: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnProductosMasVendidos_Click(object sender, EventArgs e)
        {
            try
            {
                var fechaInicio = dtpFechaInicio.Value.ToString("yyyy-MM-dd");
                var fechaFin = dtpFechaFin.Value.ToString("yyyy-MM-dd");

                var result = await _reporteService.ObtenerProductosMasVendidosAsync(fechaInicio, fechaFin, 10);

                if (result.Success)
                {
                    dgvProductosMasVendidos.DataSource = result.Data;
                }
                else
                {
                    MessageBox.Show($"Error al generar reporte: {result.Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}