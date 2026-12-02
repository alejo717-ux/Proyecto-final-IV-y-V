namespace AutoTaller.Desktop.Formularios
{
    partial class FrmReportes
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
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblTipoReporte = new Label();
            cmbTipoReporte = new ComboBox();
            chkFiltrarFechas = new CheckBox();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnExportarCsv = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(28, 28, 28);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(604, 68);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(247, 127, 0);
            lblTitulo.Location = new Point(22, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(218, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "EXPORTACIÓN DE REPORTES";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(234, 226, 183);
            lblSubtitulo.Location = new Point(24, 38);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(241, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Descarga de reportes en formato CSV";
            // 
            // lblTipoReporte
            // 
            lblTipoReporte.AutoSize = true;
            lblTipoReporte.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTipoReporte.ForeColor = Color.FromArgb(28, 28, 28);
            lblTipoReporte.Location = new Point(28, 88);
            lblTipoReporte.Name = "lblTipoReporte";
            lblTipoReporte.Size = new Size(106, 17);
            lblTipoReporte.TabIndex = 1;
            lblTipoReporte.Text = "Tipo de reporte:";
            // 
            // cmbTipoReporte
            // 
            cmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoReporte.Font = new Font("Segoe UI", 10F);
            cmbTipoReporte.FormattingEnabled = true;
            cmbTipoReporte.Location = new Point(28, 110);
            cmbTipoReporte.Name = "cmbTipoReporte";
            cmbTipoReporte.Size = new Size(260, 25);
            cmbTipoReporte.TabIndex = 2;
            // 
            // chkFiltrarFechas
            // 
            chkFiltrarFechas.AutoSize = true;
            chkFiltrarFechas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkFiltrarFechas.ForeColor = Color.FromArgb(28, 28, 28);
            chkFiltrarFechas.Location = new Point(320, 88);
            chkFiltrarFechas.Name = "chkFiltrarFechas";
            chkFiltrarFechas.Size = new Size(192, 21);
            chkFiltrarFechas.TabIndex = 3;
            chkFiltrarFechas.Text = "Filtrar por rango de fechas";
            chkFiltrarFechas.UseVisualStyleBackColor = true;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDesde.ForeColor = Color.FromArgb(28, 28, 28);
            lblDesde.Location = new Point(320, 115);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(51, 17);
            lblDesde.TabIndex = 4;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Enabled = false;
            dtpDesde.Font = new Font("Segoe UI", 9.5F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(320, 136);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(120, 24);
            dtpDesde.TabIndex = 5;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHasta.ForeColor = Color.FromArgb(28, 28, 28);
            lblHasta.Location = new Point(456, 115);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(49, 17);
            lblHasta.TabIndex = 6;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Enabled = false;
            dtpHasta.Font = new Font("Segoe UI", 9.5F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(456, 136);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(120, 24);
            dtpHasta.TabIndex = 7;
            // 
            // btnExportarCsv
            // 
            btnExportarCsv.BackColor = Color.FromArgb(247, 127, 0);
            btnExportarCsv.FlatAppearance.BorderSize = 0;
            btnExportarCsv.FlatStyle = FlatStyle.Flat;
            btnExportarCsv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportarCsv.ForeColor = Color.White;
            btnExportarCsv.Location = new Point(155, 205);
            btnExportarCsv.Name = "btnExportarCsv";
            btnExportarCsv.Size = new Size(140, 36);
            btnExportarCsv.TabIndex = 8;
            btnExportarCsv.Text = "Exportar CSV";
            btnExportarCsv.UseVisualStyleBackColor = false;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(214, 40, 40);
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(315, 205);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(130, 36);
            btnCerrar.TabIndex = 9;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 236, 200);
            CancelButton = btnCerrar;
            ClientSize = new Size(604, 275);
            Controls.Add(btnCerrar);
            Controls.Add(btnExportarCsv);
            Controls.Add(dtpHasta);
            Controls.Add(lblHasta);
            Controls.Add(dtpDesde);
            Controls.Add(lblDesde);
            Controls.Add(chkFiltrarFechas);
            Controls.Add(cmbTipoReporte);
            Controls.Add(lblTipoReporte);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AutoTaller Pro - Reportes CSV";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblTipoReporte;
        private ComboBox cmbTipoReporte;
        private CheckBox chkFiltrarFechas;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnExportarCsv;
        private Button btnCerrar;
    }
}
