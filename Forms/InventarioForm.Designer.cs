namespace POS_Refaccionaria.Forms
{
    partial class InventarioForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panel1;
        private Label label1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvStockBajo;
        private Label lblAlertas;
        private TabPage tabPage2;
        private Panel panel2;
        private TextBox txtCodigoProducto;
        private Button btnBuscarProducto;
        private TextBox txtProductoStock;
        private Label label11;
        private TextBox txtStockActual;
        private Label label12;
        private TextBox txtStockMinimo;
        private Label label13;
        private NumericUpDown numAjusteStock;
        private Label label14;
        private TextBox txtMotivoAjuste;
        private Label label15;
        private Button btnAjustarStock;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvStockBajo = new System.Windows.Forms.DataGridView();
            this.lblAlertas = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnAjustarStock = new System.Windows.Forms.Button();
            this.txtMotivoAjuste = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.numAjusteStock = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.txtStockMinimo = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtStockActual = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtProductoStock = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnBuscarProducto = new System.Windows.Forms.Button();
            this.txtCodigoProducto = new System.Windows.Forms.TextBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAjusteStock)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(900, 60);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "INVENTARIO";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(20, 70);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(860, 400);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvStockBajo);
            this.tabPage1.Controls.Add(this.lblAlertas);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(852, 374);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Stock Bajo";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvStockBajo
            // 
            this.dgvStockBajo.AllowUserToAddRows = false;
            this.dgvStockBajo.AllowUserToDeleteRows = false;
            this.dgvStockBajo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStockBajo.BackgroundColor = System.Drawing.Color.White;
            this.dgvStockBajo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockBajo.Location = new System.Drawing.Point(20, 50);
            this.dgvStockBajo.Name = "dgvStockBajo";
            this.dgvStockBajo.ReadOnly = true;
            this.dgvStockBajo.Size = new System.Drawing.Size(810, 300);
            this.dgvStockBajo.TabIndex = 1;
            // 
            // lblAlertas
            // 
            this.lblAlertas.AutoSize = true;
            this.lblAlertas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlertas.ForeColor = System.Drawing.Color.Red;
            this.lblAlertas.Location = new System.Drawing.Point(20, 20);
            this.lblAlertas.Name = "lblAlertas";
            this.lblAlertas.Size = new System.Drawing.Size(159, 15);
            this.lblAlertas.TabIndex = 0;
            this.lblAlertas.Text = "Productos con stock bajo:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnAjustarStock);
            this.tabPage2.Controls.Add(this.txtMotivoAjuste);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.numAjusteStock);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.txtStockMinimo);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.txtStockActual);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.txtProductoStock);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(852, 374);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Ajustar Stock";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnAjustarStock
            // 
            this.btnAjustarStock.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAjustarStock.FlatAppearance.BorderSize = 0;
            this.btnAjustarStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjustarStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjustarStock.ForeColor = System.Drawing.Color.White;
            this.btnAjustarStock.Location = new System.Drawing.Point(350, 300);
            this.btnAjustarStock.Name = "btnAjustarStock";
            this.btnAjustarStock.Size = new System.Drawing.Size(120, 35);
            this.btnAjustarStock.TabIndex = 11;
            this.btnAjustarStock.Text = "Ajustar Stock";
            this.btnAjustarStock.UseVisualStyleBackColor = false;
            this.btnAjustarStock.Click += new System.EventHandler(this.btnAjustarStock_Click);
            // 
            // txtMotivoAjuste
            // 
            this.txtMotivoAjuste.Location = new System.Drawing.Point(150, 250);
            this.txtMotivoAjuste.Multiline = true;
            this.txtMotivoAjuste.Name = "txtMotivoAjuste";
            this.txtMotivoAjuste.Size = new System.Drawing.Size(320, 40);
            this.txtMotivoAjuste.TabIndex = 10;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(50, 253);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(42, 13);
            this.label15.TabIndex = 9;
            this.label15.Text = "Motivo:";
            // 
            // numAjusteStock
            // 
            this.numAjusteStock.Location = new System.Drawing.Point(150, 220);
            this.numAjusteStock.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numAjusteStock.Name = "numAjusteStock";
            this.numAjusteStock.Size = new System.Drawing.Size(120, 20);
            this.numAjusteStock.TabIndex = 8;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(50, 222);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 13);
            this.label14.TabIndex = 7;
            this.label14.Text = "Nuevo Stock:";
            // 
            // txtStockMinimo
            // 
            this.txtStockMinimo.Location = new System.Drawing.Point(150, 190);
            this.txtStockMinimo.Name = "txtStockMinimo";
            this.txtStockMinimo.ReadOnly = true;
            this.txtStockMinimo.Size = new System.Drawing.Size(120, 20);
            this.txtStockMinimo.TabIndex = 6;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(50, 193);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(73, 13);
            this.label13.TabIndex = 5;
            this.label13.Text = "Stock Mínimo:";
            // 
            // txtStockActual
            // 
            this.txtStockActual.Location = new System.Drawing.Point(150, 160);
            this.txtStockActual.Name = "txtStockActual";
            this.txtStockActual.ReadOnly = true;
            this.txtStockActual.Size = new System.Drawing.Size(120, 20);
            this.txtStockActual.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(50, 163);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 13);
            this.label12.TabIndex = 3;
            this.label12.Text = "Stock Actual:";
            // 
            // txtProductoStock
            // 
            this.txtProductoStock.Location = new System.Drawing.Point(150, 130);
            this.txtProductoStock.Name = "txtProductoStock";
            this.txtProductoStock.ReadOnly = true;
            this.txtProductoStock.Size = new System.Drawing.Size(320, 20);
            this.txtProductoStock.TabIndex = 2;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(50, 133);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(53, 13);
            this.label11.TabIndex = 1;
            this.label11.Text = "Producto:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.btnBuscarProducto);
            this.panel2.Controls.Add(this.txtCodigoProducto);
            this.panel2.Location = new System.Drawing.Point(20, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(810, 80);
            this.panel2.TabIndex = 0;
            // 
            // btnBuscarProducto
            // 
            this.btnBuscarProducto.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBuscarProducto.FlatAppearance.BorderSize = 0;
            this.btnBuscarProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarProducto.ForeColor = System.Drawing.Color.White;
            this.btnBuscarProducto.Location = new System.Drawing.Point(200, 30);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(80, 23);
            this.btnBuscarProducto.TabIndex = 1;
            this.btnBuscarProducto.Text = "Buscar";
            this.btnBuscarProducto.UseVisualStyleBackColor = false;
            this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
            // 
            // txtCodigoProducto
            // 
            this.txtCodigoProducto.Location = new System.Drawing.Point(30, 32);
            this.txtCodigoProducto.Name = "txtCodigoProducto";
            this.txtCodigoProducto.Size = new System.Drawing.Size(160, 20);
            this.txtCodigoProducto.TabIndex = 0;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.Gray;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(780, 480);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // InventarioForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 530);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InventarioForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Inventario";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAjusteStock)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}