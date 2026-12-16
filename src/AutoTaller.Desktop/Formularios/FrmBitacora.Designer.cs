namespace AutoTaller.Desktop.Formularios
{
    partial class FrmBitacora
    {
        private System.ComponentModel.IContainer? components = null;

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
            pnlSuperior = new Panel();
            lblTitulo = new Label();
            lblUsuarioFiltro = new Label();
            txtUsuarioFiltro = new TextBox();
            lblAccionFiltro = new Label();
            cmbAccionFiltro = new ComboBox();
            lblTop = new Label();
            nudTop = new NumericUpDown();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvBitacora = new DataGridView();
            pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).BeginInit();
            SuspendLayout();

            // pnlSuperior
            pnlSuperior.BackColor = Color.FromArgb(0, 48, 73);
            pnlSuperior.Controls.Add(lblTitulo);
            pnlSuperior.Controls.Add(lblUsuarioFiltro);
            pnlSuperior.Controls.Add(txtUsuarioFiltro);
            pnlSuperior.Controls.Add(lblAccionFiltro);
            pnlSuperior.Controls.Add(cmbAccionFiltro);
            pnlSuperior.Controls.Add(lblTop);
            pnlSuperior.Controls.Add(nudTop);
            pnlSuperior.Controls.Add(btnBuscar);
            pnlSuperior.Controls.Add(btnLimpiar);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Height = 76;
            pnlSuperior.Location = new Point(0, 0);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(1020, 76);
            pnlSuperior.TabIndex = 0;

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(247, 127, 0);
            lblTitulo.Location = new Point(16, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(195, 20);
            lblTitulo.Text = "Bitácora de Auditoría";

            // lblUsuarioFiltro
            lblUsuarioFiltro.AutoSize = true;
            lblUsuarioFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuarioFiltro.ForeColor = Color.FromArgb(234, 226, 183);
            lblUsuarioFiltro.Location = new Point(16, 42);
            lblUsuarioFiltro.Name = "lblUsuarioFiltro";
            lblUsuarioFiltro.Size = new Size(58, 15);
            lblUsuarioFiltro.Text = "Usuario:";

            // txtUsuarioFiltro
            txtUsuarioFiltro.BackColor = Color.FromArgb(234, 226, 183);
            txtUsuarioFiltro.Font = new Font("Segoe UI", 9F);
            txtUsuarioFiltro.ForeColor = Color.FromArgb(28, 28, 28);
            txtUsuarioFiltro.Location = new Point(78, 39);
            txtUsuarioFiltro.Name = "txtUsuarioFiltro";
            txtUsuarioFiltro.Size = new Size(140, 23);
            txtUsuarioFiltro.TabIndex = 1;

            // lblAccionFiltro
            lblAccionFiltro.AutoSize = true;
            lblAccionFiltro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAccionFiltro.ForeColor = Color.FromArgb(234, 226, 183);
            lblAccionFiltro.Location = new Point(232, 42);
            lblAccionFiltro.Name = "lblAccionFiltro";
            lblAccionFiltro.Size = new Size(53, 15);
            lblAccionFiltro.Text = "Acción:";

            // cmbAccionFiltro
            cmbAccionFiltro.BackColor = Color.FromArgb(234, 226, 183);
            cmbAccionFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccionFiltro.Font = new Font("Segoe UI", 9F);
            cmbAccionFiltro.ForeColor = Color.FromArgb(28, 28, 28);
            cmbAccionFiltro.Location = new Point(288, 39);
            cmbAccionFiltro.Name = "cmbAccionFiltro";
            cmbAccionFiltro.Size = new Size(155, 23);
            cmbAccionFiltro.TabIndex = 2;

            // lblTop
            lblTop.AutoSize = true;
            lblTop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTop.ForeColor = Color.FromArgb(234, 226, 183);
            lblTop.Location = new Point(458, 42);
            lblTop.Name = "lblTop";
            lblTop.Size = new Size(44, 15);
            lblTop.Text = "Límite:";

            // nudTop
            nudTop.BackColor = Color.FromArgb(234, 226, 183);
            nudTop.Font = new Font("Segoe UI", 9F);
            nudTop.ForeColor = Color.FromArgb(28, 28, 28);
            nudTop.Location = new Point(506, 39);
            nudTop.Maximum = 200;
            nudTop.Minimum = 1;
            nudTop.Name = "nudTop";
            nudTop.Size = new Size(70, 23);
            nudTop.TabIndex = 3;
            nudTop.Value = 50;

            // btnBuscar
            btnBuscar.BackColor = Color.FromArgb(247, 127, 0);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.FromArgb(28, 28, 28);
            btnBuscar.Location = new Point(592, 38);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 25);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Filtrar";
            btnBuscar.UseVisualStyleBackColor = false;

            // btnLimpiar
            btnLimpiar.BackColor = Color.FromArgb(234, 226, 183);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(28, 28, 28);
            btnLimpiar.Location = new Point(690, 38);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(85, 25);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;

            // dgvBitacora
            dgvBitacora.AllowUserToAddRows = false;
            dgvBitacora.AllowUserToDeleteRows = false;
            dgvBitacora.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBitacora.BackgroundColor = Color.FromArgb(234, 226, 183);
            dgvBitacora.BorderStyle = BorderStyle.None;
            dgvBitacora.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);
            dgvBitacora.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(247, 127, 0);
            dgvBitacora.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBitacora.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBitacora.DefaultCellStyle.BackColor = Color.FromArgb(234, 226, 183);
            dgvBitacora.DefaultCellStyle.ForeColor = Color.FromArgb(28, 28, 28);
            dgvBitacora.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 48, 73);
            dgvBitacora.DefaultCellStyle.SelectionForeColor = Color.FromArgb(234, 226, 183);
            dgvBitacora.EnableHeadersVisualStyles = false;
            dgvBitacora.Location = new Point(16, 90);
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.ReadOnly = true;
            dgvBitacora.RowHeadersVisible = false;
            dgvBitacora.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBitacora.Size = new Size(988, 434);
            dgvBitacora.TabIndex = 6;

            // FrmBitacora
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 226, 183);
            ClientSize = new Size(1020, 540);
            Controls.Add(dgvBitacora);
            Controls.Add(pnlSuperior);
            Name = "FrmBitacora";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AutoTaller Pro - Bitácora";
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Label lblTitulo;
        private Label lblUsuarioFiltro;
        private TextBox txtUsuarioFiltro;
        private Label lblAccionFiltro;
        private ComboBox cmbAccionFiltro;
        private Label lblTop;
        private NumericUpDown nudTop;
        private Button btnBuscar;
        private Button btnLimpiar;
        private DataGridView dgvBitacora;
    }
}
