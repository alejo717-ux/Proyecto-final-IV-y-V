#nullable disable

namespace AutoTaller.Desktop.Formularios
{
    partial class FrmServicios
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
            pnlFicha = new FlowLayoutPanel();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblPrecio = new Label();
            numPrecio = new NumericUpDown();
            lblIntervaloKm = new Label();
            numKm = new NumericUpDown();
            lblIntervaloMeses = new Label();
            numMeses = new NumericUpDown();
            pnlBotones = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnDesactivar = new Button();
            dgv = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colIntervaloKm = new DataGridViewTextBoxColumn();
            colIntervaloMeses = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMeses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlBusqueda.SuspendLayout();
            pnlFicha.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();

            // pnlBusqueda
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Controls.Add(btnBuscar);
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

            // pnlFicha
            pnlFicha.Controls.Add(lblCodigo);
            pnlFicha.Controls.Add(txtCodigo);
            pnlFicha.Controls.Add(lblNombre);
            pnlFicha.Controls.Add(txtNombre);
            pnlFicha.Controls.Add(lblDescripcion);
            pnlFicha.Controls.Add(txtDescripcion);
            pnlFicha.Controls.Add(lblPrecio);
            pnlFicha.Controls.Add(numPrecio);
            pnlFicha.Controls.Add(lblIntervaloKm);
            pnlFicha.Controls.Add(numKm);
            pnlFicha.Controls.Add(lblIntervaloMeses);
            pnlFicha.Controls.Add(numMeses);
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

            // lblCodigo
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(13, 10);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(52, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código *";

            // txtCodigo
            txtCodigo.CharacterCasing = CharacterCasing.Upper;
            txtCodigo.Location = new Point(13, 28);
            txtCodigo.MaxLength = 20;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(250, 23);
            txtCodigo.TabIndex = 1;

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(13, 54);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(52, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre *";

            // txtNombre
            txtNombre.Location = new Point(13, 72);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 23);
            txtNombre.TabIndex = 3;

            // lblDescripcion
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(13, 98);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(70, 15);
            lblDescripcion.TabIndex = 4;
            lblDescripcion.Text = "Descripción";

            // txtDescripcion
            txtDescripcion.Location = new Point(13, 116);
            txtDescripcion.MaxLength = 250;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(250, 23);
            txtDescripcion.TabIndex = 5;

            // lblPrecio
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(13, 142);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(88, 15);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio (B/.) *";

            // numPrecio
            numPrecio.DecimalPlaces = 2;
            numPrecio.Location = new Point(13, 160);
            numPrecio.Maximum = new decimal(new int[] { 9999999, 0, 0, 131072 });
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(250, 23);
            numPrecio.TabIndex = 7;

            // lblIntervaloKm
            lblIntervaloKm.AutoSize = true;
            lblIntervaloKm.Location = new Point(13, 186);
            lblIntervaloKm.Name = "lblIntervaloKm";
            lblIntervaloKm.Size = new Size(166, 15);
            lblIntervaloKm.TabIndex = 8;
            lblIntervaloKm.Text = "Se repite cada (km, 0 = no)";

            // numKm
            numKm.Location = new Point(13, 204);
            numKm.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numKm.Name = "numKm";
            numKm.Size = new Size(250, 23);
            numKm.TabIndex = 9;
            numKm.ThousandsSeparator = true;

            // lblIntervaloMeses
            lblIntervaloMeses.AutoSize = true;
            lblIntervaloMeses.Location = new Point(13, 230);
            lblIntervaloMeses.Name = "lblIntervaloMeses";
            lblIntervaloMeses.Size = new Size(184, 15);
            lblIntervaloMeses.TabIndex = 10;
            lblIntervaloMeses.Text = "Se repite cada (meses, 0 = no)";

            // numMeses
            numMeses.Location = new Point(13, 248);
            numMeses.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numMeses.Name = "numMeses";
            numMeses.Size = new Size(250, 23);
            numMeses.TabIndex = 11;

            // pnlBotones
            pnlBotones.Controls.Add(btnNuevo);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnDesactivar);
            pnlBotones.AutoSize = true;
            pnlBotones.Location = new Point(10, 282);
            pnlBotones.Margin = new Padding(0, 8, 0, 0);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(240, 31);
            pnlBotones.TabIndex = 12;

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
            dgv.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colPrecio, colIntervaloKm, colIntervaloMeses });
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

            // colCodigo
            colCodigo.DataPropertyName = "Codigo";
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";

            // colNombre
            colNombre.DataPropertyName = "Nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";

            // colPrecio
            colPrecio.DataPropertyName = "Precio";
            dataGridViewCellStyle1.Format = "N2";
            colPrecio.DefaultCellStyle = dataGridViewCellStyle1;
            colPrecio.HeaderText = "Precio (B/.)";
            colPrecio.Name = "colPrecio";

            // colIntervaloKm
            colIntervaloKm.DataPropertyName = "IntervaloKm";
            colIntervaloKm.HeaderText = "Cada (km)";
            colIntervaloKm.Name = "colIntervaloKm";

            // colIntervaloMeses
            colIntervaloMeses.DataPropertyName = "IntervaloMeses";
            colIntervaloMeses.HeaderText = "Cada (meses)";
            colIntervaloMeses.Name = "colIntervaloMeses";

            // FrmServicios
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 540);
            Controls.Add(dgv);
            Controls.Add(pnlFicha);
            Controls.Add(pnlBusqueda);
            Name = "FrmServicios";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AutoTaller Pro - Servicios";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFicha.ResumeLayout(false);
            pnlFicha.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMeses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel pnlBusqueda;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private FlowLayoutPanel pnlFicha;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblPrecio;
        private NumericUpDown numPrecio;
        private Label lblIntervaloKm;
        private NumericUpDown numKm;
        private Label lblIntervaloMeses;
        private NumericUpDown numMeses;
        private FlowLayoutPanel pnlBotones;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnDesactivar;
        private DataGridView dgv;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colIntervaloKm;
        private DataGridViewTextBoxColumn colIntervaloMeses;
    }
}
