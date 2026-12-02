namespace AutoTaller.Desktop.Formularios
{
    partial class FrmMenuPrincipal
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
            menuPrincipal = new MenuStrip();
            mnuSistema = new ToolStripMenuItem();
            mnuBitacora = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            mnuReportes = new ToolStripMenuItem();
            statusPrincipal = new StatusStrip();
            tslUsuario = new ToolStripStatusLabel();
            menuPrincipal.SuspendLayout();
            statusPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.BackColor = Color.FromArgb(28, 28, 28);
            menuPrincipal.ForeColor = Color.FromArgb(234, 226, 183);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuSistema, mnuReportes });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(900, 25);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "menuPrincipal";
            // 
            // mnuSistema
            // 
            mnuSistema.DropDownItems.AddRange(new ToolStripItem[] { mnuBitacora, mnuCerrarSesion, mnuSalir });
            mnuSistema.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            mnuSistema.ForeColor = Color.FromArgb(247, 127, 0);
            mnuSistema.Name = "mnuSistema";
            mnuSistema.Size = new Size(68, 21);
            mnuSistema.Text = "Sistema";
            // 
            // mnuBitacora
            // 
            mnuBitacora.BackColor = Color.FromArgb(28, 28, 28);
            mnuBitacora.ForeColor = Color.FromArgb(234, 226, 183);
            mnuBitacora.Name = "mnuBitacora";
            mnuBitacora.Size = new Size(180, 22);
            mnuBitacora.Text = "Bitácora";
            mnuBitacora.Click += mnuBitacora_Click;
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.BackColor = Color.FromArgb(28, 28, 28);
            mnuCerrarSesion.ForeColor = Color.FromArgb(234, 226, 183);
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Size = new Size(180, 22);
            mnuCerrarSesion.Text = "Cerrar sesión";
            mnuCerrarSesion.Click += mnuCerrarSesion_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.BackColor = Color.FromArgb(28, 28, 28);
            mnuSalir.ForeColor = Color.FromArgb(214, 40, 40);
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(180, 22);
            mnuSalir.Text = "Salir";
            // 
            // mnuReportes
            // 
            mnuReportes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            mnuReportes.ForeColor = Color.FromArgb(247, 127, 0);
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Size = new Size(74, 21);
            mnuReportes.Text = "Reportes";
            // 
            // statusPrincipal
            // 
            statusPrincipal.BackColor = Color.FromArgb(0, 48, 73);
            statusPrincipal.ForeColor = Color.FromArgb(234, 226, 183);
            statusPrincipal.Items.AddRange(new ToolStripItem[] { tslUsuario });
            statusPrincipal.Location = new Point(0, 530);
            statusPrincipal.Name = "statusPrincipal";
            statusPrincipal.Size = new Size(900, 22);
            statusPrincipal.TabIndex = 2;
            statusPrincipal.Text = "statusPrincipal";
            // 
            // tslUsuario
            // 
            tslUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tslUsuario.ForeColor = Color.FromArgb(234, 226, 183);
            tslUsuario.Name = "tslUsuario";
            tslUsuario.Size = new Size(115, 17);
            tslUsuario.Text = "Usuario: cargando...";
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 226, 183);
            ClientSize = new Size(900, 552);
            Controls.Add(statusPrincipal);
            Controls.Add(menuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            Name = "FrmMenuPrincipal";
            Text = "AutoTaller Pro - Menú Principal";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            statusPrincipal.ResumeLayout(false);
            statusPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuSistema;
        private ToolStripMenuItem mnuBitacora;
        private ToolStripMenuItem mnuCerrarSesion;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuReportes;
        private StatusStrip statusPrincipal;
        private ToolStripStatusLabel tslUsuario;
    }
}
