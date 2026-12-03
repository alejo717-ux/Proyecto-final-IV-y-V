namespace AutoTaller.Desktop.Formularios
{
    partial class FrmLogin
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
            pnlEncabezado = new Panel();
            lblMarca = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();

            // pnlEncabezado
            pnlEncabezado.BackColor = Color.FromArgb(28, 28, 28);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblMarca);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(460, 76);
            pnlEncabezado.TabIndex = 4;

            // lblMarca
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblMarca.ForeColor = Color.FromArgb(247, 127, 0);
            lblMarca.Location = new Point(24, 14);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(192, 28);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "AUTOTALLER PRO";

            // lblSubtitulo
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitulo.ForeColor = Color.FromArgb(234, 226, 183);
            lblSubtitulo.Location = new Point(26, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(184, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Acceso al sistema del taller";

            // lblUsuario
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsuario.ForeColor = Color.FromArgb(28, 28, 28);
            lblUsuario.Location = new Point(55, 102);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(125, 19);
            lblUsuario.TabIndex = 5;
            lblUsuario.Text = "Usuario o correo";

            // txtUsuario
            txtUsuario.BackColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsuario.ForeColor = Color.FromArgb(28, 28, 28);
            txtUsuario.Location = new Point(55, 126);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(350, 26);
            txtUsuario.TabIndex = 0;

            // lblClave
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblClave.ForeColor = Color.FromArgb(28, 28, 28);
            lblClave.Location = new Point(55, 168);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(87, 19);
            lblClave.TabIndex = 6;
            lblClave.Text = "Contraseña";

            // txtClave
            txtClave.BackColor = Color.White;
            txtClave.BorderStyle = BorderStyle.FixedSingle;
            txtClave.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtClave.ForeColor = Color.FromArgb(28, 28, 28);
            txtClave.Location = new Point(55, 192);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(350, 26);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;

            // btnIngresar
            btnIngresar.BackColor = Color.FromArgb(247, 127, 0);
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnIngresar.ForeColor = Color.FromArgb(28, 28, 28);
            btnIngresar.Location = new Point(55, 245);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(165, 38);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;

            // btnSalir
            btnSalir.BackColor = Color.FromArgb(214, 40, 40);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(240, 245);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(165, 38);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;

            // FrmLogin
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 226, 183);
            ClientSize = new Size(460, 315);
            Controls.Add(btnSalir);
            Controls.Add(btnIngresar);
            Controls.Add(txtClave);
            Controls.Add(lblClave);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AutoTaller Pro - Iniciar Sesión";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblMarca;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnSalir;
    }
}
