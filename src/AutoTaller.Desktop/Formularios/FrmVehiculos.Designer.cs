#nullable disable

namespace AutoTaller.Desktop.Formularios
{
    partial class FrmVehiculos
    {
        private System.ComponentModel.IContainer components = null;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlBusqueda = new FlowLayoutPanel();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            chkProximos = new CheckBox();
            pnlFicha = new FlowLayoutPanel();
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblModelo = new Label();
            txtModelo = new TextBox();
            lblAnio = new Label();
            numAnio = new NumericUpDown();
            lblColor = new Label();
            txtColor = new TextBox();
            lblKm = new Label();
            numKm = new NumericUpDown();
            lblProxFecha = new Label();
            dtpProx = new DateTimePicker();
            lblProxKm = new Label();
            numProxKm = new NumericUpDown();
            pnlBotones = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnDesactivar = new Button();
            dgv = new DataGridView();
            colPlaca = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colMarca = new DataGridViewTextBoxColumn();
            colModelo = new DataGridViewTextBoxColumn();
            colKmActual = new DataGridViewTextBoxColumn();
            colProxFecha = new DataGridViewTextBoxColumn();
            colProxKm = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numProxKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlBusqueda.SuspendLayout();
            pnlFicha.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();

            // pnlBusqueda
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(chkProximos);
            pnlBusqueda.Dock = DockStyle.Top;
            pnlBusqueda.Location = new Point(0, 0);
            pnlBusqueda.Name = "pnlBusqueda";
            pnlBusqueda.Padding = new Padding(6);
            pnlBusqueda.Size = new Size(1000, 40);
            pnlBusqueda.TabIndex = 2;

            // txtBuscar
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(260, 23);
            txtBuscar.TabIndex = 0;

            // btnBuscar
            btnBuscar.AutoSize = true;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 25);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;

            // chkProximos
            chkProximos.AutoSize = true;
            chkProximos.Name = "chkProximos";
            chkProximos.Size = new Size(180, 19);
            chkProximos.TabIndex = 2;
            chkProximos.Text = "Solo mantenimiento próximo";
            chkProximos.UseVisualStyleBackColor = true;

            // pnlFicha
            pnlFicha.Controls.Add(lblCliente);
            pnlFicha.Controls.Add(cmbCliente);
            pnlFicha.Controls.Add(lblPlaca);
            pnlFicha.Controls.Add(txtPlaca);
            pnlFicha.Controls.Add(lblMarca);
            pnlFicha.Controls.Add(txtMarca);
            pnlFicha.Controls.Add(lblModelo);
            pnlFicha.Controls.Add(txtModelo);
            pnlFicha.Controls.Add(lblAnio);
            pnlFicha.Controls.Add(numAnio);
            pnlFicha.Controls.Add(lblColor);
            pnlFicha.Controls.Add(txtColor);
            pnlFicha.Controls.Add(lblKm);
            pnlFicha.Controls.Add(numKm);
            pnlFicha.Controls.Add(lblProxFecha);
            pnlFicha.Controls.Add(dtpProx);
            pnlFicha.Controls.Add(lblProxKm);
            pnlFicha.Controls.Add(numProxKm);
            pnlFicha.Controls.Add(pnlBotones);
            pnlFicha.AutoScroll = true;
            pnlFicha.Dock = DockStyle.Right;
            pnlFicha.FlowDirection = FlowDirection.TopDown;
            pnlFicha.Location = new Point(690, 40);
            pnlFicha.Name = "pnlFicha";
            pnlFicha.Padding = new Padding(10);
            pnlFicha.Size = new Size(310, 500);
            pnlFicha.TabIndex = 1;
            pnlFicha.WrapContents = false;

            // lblCliente
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(13, 10);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente *";

            // cmbCliente
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(13, 28);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(250, 23);
            cmbCliente.TabIndex = 1;

            // lblPlaca
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(13, 54);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(46, 15);
            lblPlaca.TabIndex = 2;
            lblPlaca.Text = "Placa *";

            // txtPlaca
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.Location = new Point(13, 72);
            txtPlaca.MaxLength = 10;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(250, 23);
            txtPlaca.TabIndex = 3;

            // lblMarca
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(13, 98);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(46, 15);
            lblMarca.TabIndex = 4;
            lblMarca.Text = "Marca *";

            // txtMarca
            txtMarca.Location = new Point(13, 116);
            txtMarca.MaxLength = 40;
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(250, 23);
            txtMarca.TabIndex = 5;

            // lblModelo
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(13, 142);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(52, 15);
            lblModelo.TabIndex = 6;
            lblModelo.Text = "Modelo *";

            // txtModelo
            txtModelo.Location = new Point(13, 160);
            txtModelo.MaxLength = 40;
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(250, 23);
            txtModelo.TabIndex = 7;

            // lblAnio
            lblAnio.AutoSize = true;
            lblAnio.Location = new Point(13, 186);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(34, 15);
            lblAnio.TabIndex = 8;
            lblAnio.Text = "Año *";

            // numAnio
            numAnio.Location = new Point(13, 204);
            numAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(250, 23);
            numAnio.TabIndex = 9;

            // lblColor
            lblColor.AutoSize = true;
            lblColor.Location = new Point(13, 230);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(34, 15);
            lblColor.TabIndex = 10;
            lblColor.Text = "Color";

            // txtColor
            txtColor.Location = new Point(13, 248);
            txtColor.MaxLength = 30;
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(250, 23);
            txtColor.TabIndex = 11;

            // lblKm
            lblKm.AutoSize = true;
            lblKm.Location = new Point(13, 274);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(124, 15);
            lblKm.TabIndex = 12;
            lblKm.Text = "Kilometraje actual *";

            // numKm
            numKm.Location = new Point(13, 292);
            numKm.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numKm.Name = "numKm";
            numKm.Size = new Size(250, 23);
            numKm.TabIndex = 13;
            numKm.ThousandsSeparator = true;

            // lblProxFecha
            lblProxFecha.AutoSize = true;
            lblProxFecha.Location = new Point(13, 318);
            lblProxFecha.Name = "lblProxFecha";
            lblProxFecha.Size = new Size(178, 15);
            lblProxFecha.TabIndex = 14;
            lblProxFecha.Text = "Próximo mantenimiento (fecha)";

            // dtpProx
            dtpProx.Format = DateTimePickerFormat.Short;
            dtpProx.Location = new Point(13, 336);
            dtpProx.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpProx.Name = "dtpProx";
            dtpProx.ShowCheckBox = true;
            dtpProx.Size = new Size(250, 23);
            dtpProx.TabIndex = 15;

            // lblProxKm
            lblProxKm.AutoSize = true;
            lblProxKm.Location = new Point(13, 362);
            lblProxKm.Name = "lblProxKm";
            lblProxKm.Size = new Size(262, 15);
            lblProxKm.TabIndex = 16;
            lblProxKm.Text = "Próximo mantenimiento (km, 0 = sin definir)";

            // numProxKm
            numProxKm.Location = new Point(13, 380);
            numProxKm.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numProxKm.Name = "numProxKm";
            numProxKm.Size = new Size(250, 23);
            numProxKm.TabIndex = 17;
            numProxKm.ThousandsSeparator = true;

            // pnlBotones
            pnlBotones.Controls.Add(btnNuevo);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnDesactivar);
            pnlBotones.AutoSize = true;
            pnlBotones.Location = new Point(10, 414);
            pnlBotones.Margin = new Padding(0, 8, 0, 0);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(240, 31);
            pnlBotones.TabIndex = 18;

            // btnNuevo
            btnNuevo.AutoSize = true;
            btnNuevo.Location = new Point(3, 3);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 25);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;

            // btnGuardar
            btnGuardar.AutoSize = true;
            btnGuardar.Location = new Point(84, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 25);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;

            // btnDesactivar
            btnDesactivar.AutoSize = true;
            btnDesactivar.Location = new Point(165, 3);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(82, 25);
            btnDesactivar.TabIndex = 2;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;

            // dgv
            dgv.Columns.AddRange(new DataGridViewColumn[] { colPlaca, colCliente, colMarca, colModelo, colKmActual, colProxFecha, colProxKm });
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(0, 40);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(690, 500);
            dgv.TabIndex = 0;

            // colPlaca
            colPlaca.DataPropertyName = "Placa";
            colPlaca.HeaderText = "Placa";
            colPlaca.Name = "colPlaca";

            // colCliente
            colCliente.DataPropertyName = "ClienteNombre";
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";

            // colMarca
            colMarca.DataPropertyName = "Marca";
            colMarca.HeaderText = "Marca";
            colMarca.Name = "colMarca";

            // colModelo
            colModelo.DataPropertyName = "Modelo";
            colModelo.HeaderText = "Modelo";
            colModelo.Name = "colModelo";

            // colKmActual
            colKmActual.DataPropertyName = "KmActual";
            colKmActual.HeaderText = "Km actual";
            colKmActual.Name = "colKmActual";

            // colProxFecha
            colProxFecha.DataPropertyName = "ProxMantFecha";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            colProxFecha.DefaultCellStyle = dataGridViewCellStyle1;
            colProxFecha.HeaderText = "Próx. fecha";
            colProxFecha.Name = "colProxFecha";

            // colProxKm
            colProxKm.DataPropertyName = "ProxMantKm";
            colProxKm.HeaderText = "Próx. km";
            colProxKm.Name = "colProxKm";

            // FrmVehiculos
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 540);
            Controls.Add(dgv);
            Controls.Add(pnlFicha);
            Controls.Add(pnlBusqueda);
            Name = "FrmVehiculos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AutoTaller Pro - Vehículos";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFicha.ResumeLayout(false);
            pnlFicha.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)numProxKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel pnlBusqueda;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private CheckBox chkProximos;
        private FlowLayoutPanel pnlFicha;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Label lblMarca;
        private TextBox txtMarca;
        private Label lblModelo;
        private TextBox txtModelo;
        private Label lblAnio;
        private NumericUpDown numAnio;
        private Label lblColor;
        private TextBox txtColor;
        private Label lblKm;
        private NumericUpDown numKm;
        private Label lblProxFecha;
        private DateTimePicker dtpProx;
        private Label lblProxKm;
        private NumericUpDown numProxKm;
        private FlowLayoutPanel pnlBotones;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnDesactivar;
        private DataGridView dgv;
        private DataGridViewTextBoxColumn colPlaca;
        private DataGridViewTextBoxColumn colCliente;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colKmActual;
        private DataGridViewTextBoxColumn colProxFecha;
        private DataGridViewTextBoxColumn colProxKm;
    }
}
