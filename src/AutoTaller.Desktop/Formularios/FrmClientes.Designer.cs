#nullable disable

namespace AutoTaller.Desktop.Formularios
{
    partial class FrmClientes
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
            pnlBusqueda = new FlowLayoutPanel();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            pnlFicha = new FlowLayoutPanel();
            lblTipoDocumento = new Label();
            cmbTipo = new ComboBox();
            lblNumeroDocumento = new Label();
            txtDocumento = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            pnlBotones = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnDesactivar = new Button();
            dgv = new DataGridView();
            colDocumento = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colApellido = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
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
            pnlFicha.Controls.Add(lblTipoDocumento);
            pnlFicha.Controls.Add(cmbTipo);
            pnlFicha.Controls.Add(lblNumeroDocumento);
            pnlFicha.Controls.Add(txtDocumento);
            pnlFicha.Controls.Add(lblNombre);
            pnlFicha.Controls.Add(txtNombre);
            pnlFicha.Controls.Add(lblApellido);
            pnlFicha.Controls.Add(txtApellido);
            pnlFicha.Controls.Add(lblTelefono);
            pnlFicha.Controls.Add(txtTelefono);
            pnlFicha.Controls.Add(lblCorreo);
            pnlFicha.Controls.Add(txtCorreo);
            pnlFicha.Controls.Add(lblDireccion);
            pnlFicha.Controls.Add(txtDireccion);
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

            // lblTipoDocumento
            lblTipoDocumento.AutoSize = true;
            lblTipoDocumento.Location = new Point(13, 10);
            lblTipoDocumento.Name = "lblTipoDocumento";
            lblTipoDocumento.Size = new Size(118, 15);
            lblTipoDocumento.TabIndex = 0;
            lblTipoDocumento.Text = "Tipo de documento *";

            // cmbTipo
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "CEDULA", "RUC", "PASAPORTE" });
            cmbTipo.Location = new Point(13, 28);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(250, 23);
            cmbTipo.TabIndex = 1;

            // lblNumeroDocumento
            lblNumeroDocumento.AutoSize = true;
            lblNumeroDocumento.Location = new Point(13, 54);
            lblNumeroDocumento.Name = "lblNumeroDocumento";
            lblNumeroDocumento.Size = new Size(130, 15);
            lblNumeroDocumento.TabIndex = 2;
            lblNumeroDocumento.Text = "Número de documento *";

            // txtDocumento
            txtDocumento.CharacterCasing = CharacterCasing.Upper;
            txtDocumento.Location = new Point(13, 72);
            txtDocumento.MaxLength = 25;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(250, 23);
            txtDocumento.TabIndex = 3;

            // lblNombre
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(13, 98);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(52, 15);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre *";

            // txtNombre
            txtNombre.Location = new Point(13, 116);
            txtNombre.MaxLength = 80;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 23);
            txtNombre.TabIndex = 5;

            // lblApellido
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(13, 142);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(52, 15);
            lblApellido.TabIndex = 6;
            lblApellido.Text = "Apellido";

            // txtApellido
            txtApellido.Location = new Point(13, 160);
            txtApellido.MaxLength = 80;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(250, 23);
            txtApellido.TabIndex = 7;

            // lblTelefono
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(13, 186);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(64, 15);
            lblTelefono.TabIndex = 8;
            lblTelefono.Text = "Teléfono *";

            // txtTelefono
            txtTelefono.Location = new Point(13, 204);
            txtTelefono.MaxLength = 20;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(250, 23);
            txtTelefono.TabIndex = 9;

            // lblCorreo
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(13, 230);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(40, 15);
            lblCorreo.TabIndex = 10;
            lblCorreo.Text = "Correo";

            // txtCorreo
            txtCorreo.Location = new Point(13, 248);
            txtCorreo.MaxLength = 120;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(250, 23);
            txtCorreo.TabIndex = 11;

            // lblDireccion
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(13, 274);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(58, 15);
            lblDireccion.TabIndex = 12;
            lblDireccion.Text = "Dirección";

            // txtDireccion
            txtDireccion.Location = new Point(13, 292);
            txtDireccion.MaxLength = 200;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(250, 23);
            txtDireccion.TabIndex = 13;

            // pnlBotones
            pnlBotones.Controls.Add(btnNuevo);
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnDesactivar);
            pnlBotones.AutoSize = true;
            pnlBotones.Location = new Point(10, 326);
            pnlBotones.Margin = new Padding(0, 8, 0, 0);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(240, 31);
            pnlBotones.TabIndex = 14;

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
            dgv.Columns.AddRange(new DataGridViewColumn[] { colDocumento, colNombre, colApellido, colTelefono, colCorreo });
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

            // colDocumento
            colDocumento.DataPropertyName = "NumeroDocumento";
            colDocumento.HeaderText = "Documento";
            colDocumento.Name = "colDocumento";

            // colNombre
            colNombre.DataPropertyName = "Nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";

            // colApellido
            colApellido.DataPropertyName = "Apellido";
            colApellido.HeaderText = "Apellido";
            colApellido.Name = "colApellido";

            // colTelefono
            colTelefono.DataPropertyName = "Telefono";
            colTelefono.HeaderText = "Teléfono";
            colTelefono.Name = "colTelefono";

            // colCorreo
            colCorreo.DataPropertyName = "Correo";
            colCorreo.HeaderText = "Correo";
            colCorreo.Name = "colCorreo";

            // FrmClientes
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 540);
            Controls.Add(dgv);
            Controls.Add(pnlFicha);
            Controls.Add(pnlBusqueda);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AutoTaller Pro - Clientes";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFicha.ResumeLayout(false);
            pnlFicha.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel pnlBusqueda;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private FlowLayoutPanel pnlFicha;
        private Label lblTipoDocumento;
        private ComboBox cmbTipo;
        private Label lblNumeroDocumento;
        private TextBox txtDocumento;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private FlowLayoutPanel pnlBotones;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnDesactivar;
        private DataGridView dgv;
        private DataGridViewTextBoxColumn colDocumento;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colApellido;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colCorreo;
    }
}
