namespace CapaPresentacion
{
    partial class FrmGestionPeriodos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            tabGestion = new TabControl();
            pageOperaciones = new TabPage();
            grpEstado = new GroupBox();
            lblEstadoActual = new Label();
            btnMostrarApertura = new Button();
            grpApertura = new GroupBox();
            lblNombre = new Label();
            txtNombrePeriodo = new TextBox();
            lblTipo = new Label();
            rdoImpar = new RadioButton();
            rdoPar = new RadioButton();
            btnConfirmarApertura = new Button();
            btnCancelarApertura = new Button();
            grpMigracion = new GroupBox();
            lblInfoMigracion = new Label();
            chkSeleccionarTodos = new CheckBox();
            btnProcesarMigracion = new Button();
            dgvPropuesta = new DataGridView();
            pageActas = new TabPage();
            btnRefrescarActas = new Button();
            btnGuardarBorrador = new Button();
            btnCerrarCicloDefinitivo = new Button();
            dgvActas = new DataGridView();
            lblInstruccionActas = new Label();
            tabGestion.SuspendLayout();
            pageOperaciones.SuspendLayout();
            grpEstado.SuspendLayout();
            grpApertura.SuspendLayout();
            grpMigracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPropuesta).BeginInit();
            pageActas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActas).BeginInit();
            SuspendLayout();
            // 
            // tabGestion
            // 
            tabGestion.Controls.Add(pageOperaciones);
            tabGestion.Controls.Add(pageActas);
            tabGestion.Dock = DockStyle.Fill;
            tabGestion.Location = new Point(0, 0);
            tabGestion.Name = "tabGestion";
            tabGestion.SelectedIndex = 0;
            tabGestion.Size = new Size(1000, 700);
            tabGestion.TabIndex = 0;
            // 
            // pageOperaciones
            // 
            pageOperaciones.BackColor = Color.White;
            pageOperaciones.Controls.Add(grpEstado);
            pageOperaciones.Controls.Add(grpApertura);
            pageOperaciones.Controls.Add(grpMigracion);
            pageOperaciones.Location = new Point(4, 24);
            pageOperaciones.Name = "pageOperaciones";
            pageOperaciones.Padding = new Padding(10);
            pageOperaciones.Size = new Size(992, 672);
            pageOperaciones.TabIndex = 0;
            pageOperaciones.Text = "1. Apertura y Migración";
            // 
            // grpEstado
            // 
            grpEstado.Controls.Add(lblEstadoActual);
            grpEstado.Controls.Add(btnMostrarApertura);
            grpEstado.Location = new Point(20, 20);
            grpEstado.Name = "grpEstado";
            grpEstado.Size = new Size(940, 80);
            grpEstado.TabIndex = 0;
            grpEstado.TabStop = false;
            grpEstado.Text = "Estado del Sistema";
            // 
            // lblEstadoActual
            // 
            lblEstadoActual.AutoSize = true;
            lblEstadoActual.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEstadoActual.Location = new Point(20, 30);
            lblEstadoActual.Name = "lblEstadoActual";
            lblEstadoActual.Size = new Size(27, 25);
            lblEstadoActual.TabIndex = 0;
            lblEstadoActual.Text = "...";
            // 
            // btnMostrarApertura
            // 
            btnMostrarApertura.BackColor = Color.SeaGreen;
            btnMostrarApertura.ForeColor = Color.White;
            btnMostrarApertura.Location = new Point(774, 22);
            btnMostrarApertura.Name = "btnMostrarApertura";
            btnMostrarApertura.Size = new Size(126, 35);
            btnMostrarApertura.TabIndex = 1;
            btnMostrarApertura.Text = "APERTURAR NUEVO";
            btnMostrarApertura.UseVisualStyleBackColor = false;
            btnMostrarApertura.Click += btnMostrarApertura_Click;
            // 
            // grpApertura
            // 
            grpApertura.BackColor = Color.AliceBlue;
            grpApertura.Controls.Add(lblNombre);
            grpApertura.Controls.Add(txtNombrePeriodo);
            grpApertura.Controls.Add(lblTipo);
            grpApertura.Controls.Add(rdoImpar);
            grpApertura.Controls.Add(rdoPar);
            grpApertura.Controls.Add(btnConfirmarApertura);
            grpApertura.Controls.Add(btnCancelarApertura);
            grpApertura.Location = new Point(20, 110);
            grpApertura.Name = "grpApertura";
            grpApertura.Size = new Size(940, 80);
            grpApertura.TabIndex = 1;
            grpApertura.TabStop = false;
            grpApertura.Text = "Nuevo Periodo";
            grpApertura.Visible = false;
            // 
            // lblNombre
            // 
            lblNombre.Location = new Point(25, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(163, 23);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre(Ejm. Año-Periodo):";
            // 
            // txtNombrePeriodo
            // 
            txtNombrePeriodo.Location = new Point(194, 28);
            txtNombrePeriodo.Name = "txtNombrePeriodo";
            txtNombrePeriodo.Size = new Size(100, 23);
            txtNombrePeriodo.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.Location = new Point(391, 32);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(64, 23);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Semestres:";
            lblTipo.Click += lblTipo_Click;
            // 
            // rdoImpar
            // 
            rdoImpar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoImpar.Location = new Point(473, 27);
            rdoImpar.Name = "rdoImpar";
            rdoImpar.Size = new Size(104, 24);
            rdoImpar.TabIndex = 3;
            rdoImpar.Text = "I,III,V";
            // 
            // rdoPar
            // 
            rdoPar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoPar.Location = new Point(594, 27);
            rdoPar.Name = "rdoPar";
            rdoPar.Size = new Size(104, 24);
            rdoPar.TabIndex = 4;
            rdoPar.Text = "II,VI;VI";
            rdoPar.CheckedChanged += rdoPar_CheckedChanged;
            // 
            // btnConfirmarApertura
            // 
            btnConfirmarApertura.Location = new Point(774, 31);
            btnConfirmarApertura.Name = "btnConfirmarApertura";
            btnConfirmarApertura.Size = new Size(75, 23);
            btnConfirmarApertura.TabIndex = 5;
            btnConfirmarApertura.Text = "Guardar";
            btnConfirmarApertura.Click += btnConfirmarApertura_Click;
            // 
            // btnCancelarApertura
            // 
            btnCancelarApertura.Location = new Point(859, 32);
            btnCancelarApertura.Name = "btnCancelarApertura";
            btnCancelarApertura.Size = new Size(75, 23);
            btnCancelarApertura.TabIndex = 6;
            btnCancelarApertura.Text = "Cancelar";
            btnCancelarApertura.Click += btnCancelarApertura_Click;
            // 
            // grpMigracion
            // 
            grpMigracion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpMigracion.Controls.Add(lblInfoMigracion);
            grpMigracion.Controls.Add(chkSeleccionarTodos);
            grpMigracion.Controls.Add(btnProcesarMigracion);
            grpMigracion.Controls.Add(dgvPropuesta);
            grpMigracion.Location = new Point(20, 200);
            grpMigracion.Name = "grpMigracion";
            grpMigracion.Size = new Size(965, 450);
            grpMigracion.TabIndex = 2;
            grpMigracion.TabStop = false;
            grpMigracion.Text = "Promoción Masiva";
            // 
            // lblInfoMigracion
            // 
            lblInfoMigracion.AutoSize = true;
            lblInfoMigracion.Location = new Point(20, 30);
            lblInfoMigracion.Name = "lblInfoMigracion";
            lblInfoMigracion.Size = new Size(223, 15);
            lblInfoMigracion.TabIndex = 0;
            lblInfoMigracion.Text = "Lista de sugerencia basada en el historial.";
            lblInfoMigracion.Click += lblInfoMigracion_Click;
            // 
            // chkSeleccionarTodos
            // 
            chkSeleccionarTodos.Checked = true;
            chkSeleccionarTodos.CheckState = CheckState.Checked;
            chkSeleccionarTodos.Location = new Point(25, 60);
            chkSeleccionarTodos.Name = "chkSeleccionarTodos";
            chkSeleccionarTodos.Size = new Size(104, 24);
            chkSeleccionarTodos.TabIndex = 1;
            chkSeleccionarTodos.Text = "Todos";
            chkSeleccionarTodos.CheckedChanged += chkSeleccionarTodos_CheckedChanged;
            // 
            // btnProcesarMigracion
            // 
            btnProcesarMigracion.BackColor = Color.Orange;
            btnProcesarMigracion.Location = new Point(700, 40);
            btnProcesarMigracion.Name = "btnProcesarMigracion";
            btnProcesarMigracion.Size = new Size(200, 35);
            btnProcesarMigracion.TabIndex = 2;
            btnProcesarMigracion.Text = "PROCESAR SELECCIONADOS";
            btnProcesarMigracion.UseVisualStyleBackColor = false;
            btnProcesarMigracion.Click += btnProcesarMigracion_Click;
            // 
            // dgvPropuesta
            // 
            dgvPropuesta.AllowUserToAddRows = false;
            dgvPropuesta.Location = new Point(20, 90);
            dgvPropuesta.Name = "dgvPropuesta";
            dgvPropuesta.RowHeadersVisible = false;
            dgvPropuesta.Size = new Size(900, 270);
            dgvPropuesta.TabIndex = 3;
            // 
            // pageActas
            // 
            pageActas.BackColor = Color.White;
            pageActas.Controls.Add(btnRefrescarActas);
            pageActas.Controls.Add(btnGuardarBorrador);
            pageActas.Controls.Add(btnCerrarCicloDefinitivo);
            pageActas.Controls.Add(dgvActas);
            pageActas.Controls.Add(lblInstruccionActas);
            pageActas.Location = new Point(4, 24);
            pageActas.Name = "pageActas";
            pageActas.Padding = new Padding(20);
            pageActas.Size = new Size(992, 672);
            pageActas.TabIndex = 1;
            pageActas.Text = "2. Cierre de Actas";
            // 
            // btnRefrescarActas
            // 
            btnRefrescarActas.Location = new Point(20, 50);
            btnRefrescarActas.Name = "btnRefrescarActas";
            btnRefrescarActas.Size = new Size(104, 30);
            btnRefrescarActas.TabIndex = 0;
            btnRefrescarActas.Text = "Recargar Lista";
            btnRefrescarActas.Click += btnRefrescarActas_Click;
            // 
            // btnGuardarBorrador
            // 
            btnGuardarBorrador.BackColor = Color.SteelBlue;
            btnGuardarBorrador.ForeColor = Color.White;
            btnGuardarBorrador.Location = new Point(185, 50);
            btnGuardarBorrador.Name = "btnGuardarBorrador";
            btnGuardarBorrador.Size = new Size(129, 30);
            btnGuardarBorrador.TabIndex = 1;
            btnGuardarBorrador.Text = "GUARDAR CAMBIOS ";
            btnGuardarBorrador.UseVisualStyleBackColor = false;
            btnGuardarBorrador.Click += btnGuardarBorrador_Click;
            // 
            // btnCerrarCicloDefinitivo
            // 
            btnCerrarCicloDefinitivo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarCicloDefinitivo.BackColor = Color.IndianRed;
            btnCerrarCicloDefinitivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrarCicloDefinitivo.ForeColor = Color.White;
            btnCerrarCicloDefinitivo.Location = new Point(761, 45);
            btnCerrarCicloDefinitivo.Name = "btnCerrarCicloDefinitivo";
            btnCerrarCicloDefinitivo.Size = new Size(121, 40);
            btnCerrarCicloDefinitivo.TabIndex = 2;
            btnCerrarCicloDefinitivo.Text = "CERRAR PERIODO";
            btnCerrarCicloDefinitivo.TextAlign = ContentAlignment.MiddleRight;
            btnCerrarCicloDefinitivo.UseVisualStyleBackColor = false;
            btnCerrarCicloDefinitivo.Click += btnCerrarCiclo_Click;
            // 
            // dgvActas
            // 
            dgvActas.AllowUserToAddRows = false;
            dgvActas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvActas.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvActas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvActas.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvActas.EnableHeadersVisualStyles = false;
            dgvActas.GridColor = SystemColors.ScrollBar;
            dgvActas.Location = new Point(20, 100);
            dgvActas.Name = "dgvActas";
            dgvActas.RowHeadersVisible = false;
            dgvActas.Size = new Size(964, 564);
            dgvActas.TabIndex = 3;
            // 
            // lblInstruccionActas
            // 
            lblInstruccionActas.Dock = DockStyle.Top;
            lblInstruccionActas.Font = new Font("Segoe UI", 10F);
            lblInstruccionActas.ForeColor = Color.DimGray;
            lblInstruccionActas.Location = new Point(20, 20);
            lblInstruccionActas.Name = "lblInstruccionActas";
            lblInstruccionActas.Size = new Size(952, 40);
            lblInstruccionActas.TabIndex = 4;
            lblInstruccionActas.Text = "Complete la condición final de los alumnos antes de cerrar el periodo. Los cambios se guardan como borrador.";
            // 
            // FrmGestionPeriodos
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 700);
            Controls.Add(tabGestion);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmGestionPeriodos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Periodos";
            tabGestion.ResumeLayout(false);
            pageOperaciones.ResumeLayout(false);
            grpEstado.ResumeLayout(false);
            grpEstado.PerformLayout();
            grpApertura.ResumeLayout(false);
            grpApertura.PerformLayout();
            grpMigracion.ResumeLayout(false);
            grpMigracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPropuesta).EndInit();
            pageActas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvActas).EndInit();
            ResumeLayout(false);

            /*this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "FrmGestionPeriodos"¨*/
        }

        #endregion

        private System.Windows.Forms.TabControl tabGestion;
        private System.Windows.Forms.TabPage pageOperaciones;
        private System.Windows.Forms.TabPage pageActas;

        // TAB 1
        private System.Windows.Forms.GroupBox grpEstado;
        private System.Windows.Forms.Label lblEstadoActual;
        private System.Windows.Forms.Button btnMostrarApertura;
        private System.Windows.Forms.GroupBox grpApertura;
        private System.Windows.Forms.Label lblNombre, lblTipo;
        private System.Windows.Forms.TextBox txtNombrePeriodo;
        private System.Windows.Forms.RadioButton rdoImpar, rdoPar;
        private System.Windows.Forms.Button btnConfirmarApertura, btnCancelarApertura;
        private System.Windows.Forms.GroupBox grpMigracion;
        private System.Windows.Forms.Label lblInfoMigracion;
        private System.Windows.Forms.Button btnProcesarMigracion;
        private System.Windows.Forms.DataGridView dgvPropuesta;
        private System.Windows.Forms.CheckBox chkSeleccionarTodos;

        // TAB 2
        private System.Windows.Forms.Label lblInstruccionActas;
        private System.Windows.Forms.DataGridView dgvActas;
        private System.Windows.Forms.Button btnGuardarBorrador;
        private System.Windows.Forms.Button btnCerrarCicloDefinitivo;
        private System.Windows.Forms.Button btnRefrescarActas;
    }
}