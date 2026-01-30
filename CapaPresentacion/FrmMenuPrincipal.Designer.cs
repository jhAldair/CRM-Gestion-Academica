namespace CapaPresentacion
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
            pnlMenu = new Panel();
            btnSalir = new Button();
            btnConfiguracion = new Button();
            btnAdministrar = new Button();
            btnReportes = new Button();
            btnAlumnos = new Button();
            pnlContenedor = new Panel();
            pnlHeader = new Panel();
            btnMinimizar = new Button();
            pnlMenu.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(45, 45, 48);
            pnlMenu.Controls.Add(btnSalir);
            pnlMenu.Controls.Add(btnConfiguracion);
            pnlMenu.Controls.Add(btnAdministrar);
            pnlMenu.Controls.Add(btnReportes);
            pnlMenu.Controls.Add(btnAlumnos);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 30);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 681);
            pnlMenu.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.Dock = DockStyle.Top;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.White;
            btnSalir.Image = Properties.Resources.cerrarSesion32;
            btnSalir.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalir.Location = new Point(0, 200);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(200, 50);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Dock = DockStyle.Top;
            btnConfiguracion.FlatAppearance.BorderSize = 0;
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Image = Properties.Resources.ajustes;
            btnConfiguracion.ImageAlign = ContentAlignment.MiddleLeft;
            btnConfiguracion.Location = new Point(0, 150);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(200, 50);
            btnConfiguracion.TabIndex = 2;
            btnConfiguracion.Text = "CONFIGURACIONES";
            btnConfiguracion.UseVisualStyleBackColor = true;
            // 
            // btnAdministrar
            // 
            btnAdministrar.Dock = DockStyle.Top;
            btnAdministrar.FlatAppearance.BorderSize = 0;
            btnAdministrar.FlatStyle = FlatStyle.Flat;
            btnAdministrar.ForeColor = Color.White;
            btnAdministrar.Image = (Image)resources.GetObject("btnAdministrar.Image");
            btnAdministrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdministrar.Location = new Point(0, 100);
            btnAdministrar.Name = "btnAdministrar";
            btnAdministrar.Size = new Size(200, 50);
            btnAdministrar.TabIndex = 4;
            btnAdministrar.Text = "ADMINISTRAR";
            btnAdministrar.UseVisualStyleBackColor = true;
            btnAdministrar.Click += btnAdministrar_Click;
            // 
            // btnReportes
            // 
            btnReportes.Dock = DockStyle.Top;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.ForeColor = Color.White;
            btnReportes.Image = Properties.Resources.icons8_graph_report_32;
            btnReportes.ImageAlign = ContentAlignment.MiddleLeft;
            btnReportes.Location = new Point(0, 50);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(200, 50);
            btnReportes.TabIndex = 1;
            btnReportes.Text = "REPORTES";
            btnReportes.UseVisualStyleBackColor = true;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnAlumnos
            // 
            btnAlumnos.Dock = DockStyle.Top;
            btnAlumnos.FlatAppearance.BorderSize = 0;
            btnAlumnos.FlatStyle = FlatStyle.Flat;
            btnAlumnos.ForeColor = Color.White;
            btnAlumnos.Image = Properties.Resources.iconoEstud;
            btnAlumnos.ImageAlign = ContentAlignment.MiddleLeft;
            btnAlumnos.Location = new Point(0, 0);
            btnAlumnos.Name = "btnAlumnos";
            btnAlumnos.Size = new Size(200, 50);
            btnAlumnos.TabIndex = 0;
            btnAlumnos.Text = "ESTUDIANTES";
            btnAlumnos.UseVisualStyleBackColor = true;
            btnAlumnos.Click += btnAlumnos_Click;
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = SystemColors.ButtonFace;
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlContenedor.ForeColor = SystemColors.ControlText;
            pnlContenedor.Location = new Point(200, 30);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1034, 681);
            pnlContenedor.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.SeaGreen;
            pnlHeader.Controls.Add(btnMinimizar);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1234, 30);
            pnlHeader.TabIndex = 0;
            // 
            // btnMinimizar
            // 
            btnMinimizar.BackColor = Color.Honeydew;
            btnMinimizar.Dock = DockStyle.Right;
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinimizar.Location = new Point(1194, 0);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(40, 30);
            btnMinimizar.TabIndex = 0;
            btnMinimizar.Text = "-";
            btnMinimizar.UseVisualStyleBackColor = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 711);
            Controls.Add(pnlContenedor);
            Controls.Add(pnlMenu);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmMenuPrincipal";
            Text = "FrmMenuPrincipal";
            pnlMenu.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlContenedor;
        private Button btnConfiguracion;
        private Button btnReportes;
        private Button btnAlumnos;
        private Button btnSalir;
        private Button btnAdministrar;
        private Panel pnlHeader;
        private Button btnMinimizar;
    }
}