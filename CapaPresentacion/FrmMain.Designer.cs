namespace CapaPresentacion
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            splitMain = new SplitContainer();
            grpListado = new GroupBox();
            cboSemestre = new ComboBox();
            label2 = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dgvAlumnos = new DataGridView();
            lblTotal = new Label();
            tabFicha = new TabControl();
            pageIdentidad = new TabPage();
            grpApoderado = new GroupBox();
            lblNomApo = new Label();
            txtNomApo = new TextBox();
            lblCelApo = new Label();
            txtCelApo = new TextBox();
            btnGuardarApoderado = new Button();
            grpContacto = new GroupBox();
            lblCelular = new Label();
            txtCelular = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDistrito = new Label();
            cboDistrito = new ComboBox();
            btnGuardarContacto = new Button();
            grpDatosPersonales = new GroupBox();
            picFoto = new PictureBox();
            txtAnioIngreso = new TextBox();
            btnNuevo = new Button();
            btnGuardarBasico = new Button();
            btnCargarFoto = new Button();
            txtDNI = new TextBox();
            label1 = new Label();
            lblNacimiento = new Label();
            dtpNacimiento = new DateTimePicker();
            txtApeMat = new TextBox();
            lblDNI = new Label();
            lblApeMat = new Label();
            txtApePat = new TextBox();
            lblNombres = new Label();
            lblApePat = new Label();
            txtNombres = new TextBox();
            grpUbicacion = new GroupBox();
            lblCiclo = new Label();
            cboCiclo = new ComboBox();
            lblTurno = new Label();
            cboTurno = new ComboBox();
            btnGuardarUbicacion = new Button();
            pagePerfil = new TabPage();
            grbPerfil = new GroupBox();
            cboCanal = new ComboBox();
            btnGuardarPerfil = new Button();
            lblSituacion = new Label();
            lblMotivo = new Label();
            cboSituacion = new ComboBox();
            lblCanal = new Label();
            cboMotivo = new ComboBox();
            pageSalud = new TabPage();
            grbFichaMedica = new GroupBox();
            lblSangre = new Label();
            btnGuardarSalud = new Button();
            txtSangre = new TextBox();
            lblCondiciones = new Label();
            txtSeguro = new TextBox();
            lblAlergias = new Label();
            txtAlergias = new TextBox();
            lblSeguro = new Label();
            txtCondiciones = new TextBox();
            pageDocumentos = new TabPage();
            btnEliminarDoc = new Button();
            lblNombreDoc = new Label();
            txtNombreDoc = new TextBox();
            btnAdjuntarDoc = new Button();
            dgvBoletas = new DataGridView();
            btnAbrirDoc = new Button();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            tabFicha.SuspendLayout();
            pageIdentidad.SuspendLayout();
            grpApoderado.SuspendLayout();
            grpContacto.SuspendLayout();
            grpDatosPersonales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            grpUbicacion.SuspendLayout();
            pagePerfil.SuspendLayout();
            grbPerfil.SuspendLayout();
            pageSalud.SuspendLayout();
            grbFichaMedica.SuspendLayout();
            pageDocumentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBoletas).BeginInit();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(grpListado);
            splitMain.Panel1.Paint += splitMain_Panel1_Paint;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.AutoScroll = true;
            splitMain.Panel2.Controls.Add(tabFicha);
            splitMain.Size = new Size(1100, 700);
            splitMain.SplitterDistance = 350;
            splitMain.TabIndex = 1;
            // 
            // grpListado
            // 
            grpListado.Controls.Add(cboSemestre);
            grpListado.Controls.Add(label2);
            grpListado.Controls.Add(txtBuscar);
            grpListado.Controls.Add(btnBuscar);
            grpListado.Controls.Add(dgvAlumnos);
            grpListado.Controls.Add(lblTotal);
            grpListado.Dock = DockStyle.Left;
            grpListado.Location = new Point(0, 0);
            grpListado.Name = "grpListado";
            grpListado.Padding = new Padding(10);
            grpListado.Size = new Size(347, 700);
            grpListado.TabIndex = 0;
            grpListado.TabStop = false;
            grpListado.Text = "Lista de Estudiantes";
            // 
            // cboSemestre
            // 
            cboSemestre.Location = new Point(72, 24);
            cboSemestre.Name = "cboSemestre";
            cboSemestre.Size = new Size(72, 23);
            cboSemestre.TabIndex = 5;
            cboSemestre.SelectedIndexChanged += cboSemestre_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 29);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 4;
            label2.Text = "Semestre :";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(15, 97);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por DNI o Apellido...";
            txtBuscar.Size = new Size(220, 23);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(241, 96);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(51, 27);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAlumnos.BackgroundColor = Color.WhiteSmoke;
            dgvAlumnos.Location = new Point(5, 137);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.RowHeadersVisible = false;
            dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnos.Size = new Size(329, 533);
            dgvAlumnos.TabIndex = 2;
            dgvAlumnos.CellClick += dgvAlumnos_CellClick;
            dgvAlumnos.CellContentClick += dgvAlumnos_CellContentClick;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(15, 680);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 15);
            lblTotal.TabIndex = 3;
            // 
            // tabFicha
            // 
            tabFicha.Controls.Add(pageIdentidad);
            tabFicha.Controls.Add(pagePerfil);
            tabFicha.Controls.Add(pageSalud);
            tabFicha.Controls.Add(pageDocumentos);
            tabFicha.Dock = DockStyle.Fill;
            tabFicha.Location = new Point(0, 0);
            tabFicha.Name = "tabFicha";
            tabFicha.SelectedIndex = 0;
            tabFicha.Size = new Size(746, 700);
            tabFicha.TabIndex = 0;
            // 
            // pageIdentidad
            // 
            pageIdentidad.BackColor = Color.White;
            pageIdentidad.Controls.Add(grpApoderado);
            pageIdentidad.Controls.Add(grpContacto);
            pageIdentidad.Controls.Add(grpDatosPersonales);
            pageIdentidad.Controls.Add(grpUbicacion);
            pageIdentidad.Location = new Point(4, 24);
            pageIdentidad.Name = "pageIdentidad";
            pageIdentidad.Padding = new Padding(3);
            pageIdentidad.Size = new Size(738, 672);
            pageIdentidad.TabIndex = 0;
            pageIdentidad.Text = "1. Ficha Personal";
            pageIdentidad.Click += pageIdentidad_Click;
            // 
            // grpApoderado
            // 
            grpApoderado.Controls.Add(lblNomApo);
            grpApoderado.Controls.Add(txtNomApo);
            grpApoderado.Controls.Add(lblCelApo);
            grpApoderado.Controls.Add(txtCelApo);
            grpApoderado.Controls.Add(btnGuardarApoderado);
            grpApoderado.Location = new Point(5, 520);
            grpApoderado.Name = "grpApoderado";
            grpApoderado.Size = new Size(600, 95);
            grpApoderado.TabIndex = 18;
            grpApoderado.TabStop = false;
            grpApoderado.Text = "Datos del Apoderado";
            // 
            // lblNomApo
            // 
            lblNomApo.Location = new Point(6, 25);
            lblNomApo.Name = "lblNomApo";
            lblNomApo.Size = new Size(94, 23);
            lblNomApo.TabIndex = 0;
            lblNomApo.Text = "Nombres Ape:";
            lblNomApo.TextAlign = ContentAlignment.TopRight;
            // 
            // txtNomApo
            // 
            txtNomApo.Location = new Point(100, 22);
            txtNomApo.Name = "txtNomApo";
            txtNomApo.Size = new Size(312, 23);
            txtNomApo.TabIndex = 1;
            // 
            // lblCelApo
            // 
            lblCelApo.Location = new Point(40, 62);
            lblCelApo.Name = "lblCelApo";
            lblCelApo.Size = new Size(60, 23);
            lblCelApo.TabIndex = 2;
            lblCelApo.Text = "Celular:";
            lblCelApo.TextAlign = ContentAlignment.TopRight;
            // 
            // txtCelApo
            // 
            txtCelApo.Location = new Point(100, 59);
            txtCelApo.Name = "txtCelApo";
            txtCelApo.Size = new Size(100, 23);
            txtCelApo.TabIndex = 3;
            // 
            // btnGuardarApoderado
            // 
            btnGuardarApoderado.Location = new Point(520, 59);
            btnGuardarApoderado.Name = "btnGuardarApoderado";
            btnGuardarApoderado.Size = new Size(75, 30);
            btnGuardarApoderado.TabIndex = 4;
            btnGuardarApoderado.Text = "Actualizar";
            btnGuardarApoderado.UseVisualStyleBackColor = true;
            btnGuardarApoderado.Click += btnGuardarApoderado_Click_1;
            // 
            // grpContacto
            // 
            grpContacto.Controls.Add(lblCelular);
            grpContacto.Controls.Add(txtCelular);
            grpContacto.Controls.Add(lblCorreo);
            grpContacto.Controls.Add(txtCorreo);
            grpContacto.Controls.Add(lblDistrito);
            grpContacto.Controls.Add(cboDistrito);
            grpContacto.Controls.Add(btnGuardarContacto);
            grpContacto.Location = new Point(5, 370);
            grpContacto.Name = "grpContacto";
            grpContacto.Size = new Size(600, 126);
            grpContacto.TabIndex = 17;
            grpContacto.TabStop = false;
            grpContacto.Text = "Datos de Contacto ";
            // 
            // lblCelular
            // 
            lblCelular.Location = new Point(20, 35);
            lblCelular.Name = "lblCelular";
            lblCelular.Size = new Size(80, 20);
            lblCelular.TabIndex = 0;
            lblCelular.Text = "Celular:";
            lblCelular.TextAlign = ContentAlignment.TopRight;
            lblCelular.Click += lblCelular_Click;
            // 
            // txtCelular
            // 
            txtCelular.Location = new Point(100, 32);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(150, 23);
            txtCelular.TabIndex = 1;
            // 
            // lblCorreo
            // 
            lblCorreo.Location = new Point(261, 35);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(60, 23);
            lblCorreo.TabIndex = 2;
            lblCorreo.Text = "E-mail:";
            lblCorreo.TextAlign = ContentAlignment.TopRight;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(324, 32);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(200, 23);
            txtCorreo.TabIndex = 3;
            // 
            // lblDistrito
            // 
            lblDistrito.Location = new Point(20, 80);
            lblDistrito.Name = "lblDistrito";
            lblDistrito.Size = new Size(80, 23);
            lblDistrito.TabIndex = 4;
            lblDistrito.Text = "Distrito:";
            lblDistrito.TextAlign = ContentAlignment.TopRight;
            // 
            // cboDistrito
            // 
            cboDistrito.Location = new Point(100, 77);
            cboDistrito.Name = "cboDistrito";
            cboDistrito.Size = new Size(150, 23);
            cboDistrito.TabIndex = 5;
            // 
            // btnGuardarContacto
            // 
            btnGuardarContacto.Location = new Point(520, 90);
            btnGuardarContacto.Name = "btnGuardarContacto";
            btnGuardarContacto.Size = new Size(75, 30);
            btnGuardarContacto.TabIndex = 6;
            btnGuardarContacto.Text = "Actualizar";
            btnGuardarContacto.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarContacto.UseVisualStyleBackColor = true;
            btnGuardarContacto.Click += btnGuardarContacto_Click_1;
            // 
            // grpDatosPersonales
            // 
            grpDatosPersonales.Controls.Add(picFoto);
            grpDatosPersonales.Controls.Add(txtAnioIngreso);
            grpDatosPersonales.Controls.Add(btnNuevo);
            grpDatosPersonales.Controls.Add(btnGuardarBasico);
            grpDatosPersonales.Controls.Add(btnCargarFoto);
            grpDatosPersonales.Controls.Add(txtDNI);
            grpDatosPersonales.Controls.Add(label1);
            grpDatosPersonales.Controls.Add(lblNacimiento);
            grpDatosPersonales.Controls.Add(dtpNacimiento);
            grpDatosPersonales.Controls.Add(txtApeMat);
            grpDatosPersonales.Controls.Add(lblDNI);
            grpDatosPersonales.Controls.Add(lblApeMat);
            grpDatosPersonales.Controls.Add(txtApePat);
            grpDatosPersonales.Controls.Add(lblNombres);
            grpDatosPersonales.Controls.Add(lblApePat);
            grpDatosPersonales.Controls.Add(txtNombres);
            grpDatosPersonales.Location = new Point(5, 5);
            grpDatosPersonales.Margin = new Padding(5);
            grpDatosPersonales.Name = "grpDatosPersonales";
            grpDatosPersonales.Size = new Size(600, 270);
            grpDatosPersonales.TabIndex = 16;
            grpDatosPersonales.TabStop = false;
            grpDatosPersonales.Text = "Datos personales";
            // 
            // picFoto
            // 
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            picFoto.Location = new Point(5, 29);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(120, 150);
            picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            picFoto.TabIndex = 0;
            picFoto.TabStop = false;
            // 
            // txtAnioIngreso
            // 
            txtAnioIngreso.Location = new Point(256, 58);
            txtAnioIngreso.Name = "txtAnioIngreso";
            txtAnioIngreso.Size = new Size(120, 23);
            txtAnioIngreso.TabIndex = 15;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(533, 12);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(62, 40);
            btnNuevo.TabIndex = 13;
            btnNuevo.Text = "NUEVO";
            btnNuevo.TextAlign = ContentAlignment.MiddleRight;
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardarBasico
            // 
            btnGuardarBasico.BackColor = Color.SeaGreen;
            btnGuardarBasico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardarBasico.ForeColor = Color.White;
            btnGuardarBasico.Location = new Point(259, 224);
            btnGuardarBasico.Name = "btnGuardarBasico";
            btnGuardarBasico.Size = new Size(100, 40);
            btnGuardarBasico.TabIndex = 12;
            btnGuardarBasico.Text = "Guardar";
            btnGuardarBasico.UseVisualStyleBackColor = false;
            btnGuardarBasico.Click += btnGuardarBasico_Click;
            // 
            // btnCargarFoto
            // 
            btnCargarFoto.Location = new Point(6, 187);
            btnCargarFoto.Name = "btnCargarFoto";
            btnCargarFoto.Size = new Size(120, 25);
            btnCargarFoto.TabIndex = 1;
            btnCargarFoto.Text = "Subir Foto";
            btnCargarFoto.UseVisualStyleBackColor = true;
            btnCargarFoto.Click += btnCargarFoto_Click;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(256, 29);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(120, 23);
            txtDNI.TabIndex = 3;
            // 
            // label1
            // 
            label1.Location = new Point(157, 64);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 12;
            label1.Text = "Año de Ingreso:";
            // 
            // lblNacimiento
            // 
            lblNacimiento.Location = new Point(157, 180);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(90, 23);
            lblNacimiento.TabIndex = 10;
            lblNacimiento.Text = "F. Nacimiento:";
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(256, 174);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(120, 23);
            dtpNacimiento.TabIndex = 11;
            // 
            // txtApeMat
            // 
            txtApeMat.Location = new Point(256, 145);
            txtApeMat.Name = "txtApeMat";
            txtApeMat.Size = new Size(250, 23);
            txtApeMat.TabIndex = 9;
            // 
            // lblDNI
            // 
            lblDNI.Location = new Point(157, 38);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(33, 20);
            lblDNI.TabIndex = 2;
            lblDNI.Text = "DNI:";
            lblDNI.Click += lblDNI_Click;
            // 
            // lblApeMat
            // 
            lblApeMat.Location = new Point(157, 153);
            lblApeMat.Name = "lblApeMat";
            lblApeMat.Size = new Size(83, 23);
            lblApeMat.TabIndex = 8;
            lblApeMat.Text = "Ap. Materno:";
            // 
            // txtApePat
            // 
            txtApePat.Location = new Point(256, 116);
            txtApePat.Name = "txtApePat";
            txtApePat.Size = new Size(250, 23);
            txtApePat.TabIndex = 7;
            // 
            // lblNombres
            // 
            lblNombres.Location = new Point(157, 94);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(59, 21);
            lblNombres.TabIndex = 4;
            lblNombres.Text = "Nombres:";
            // 
            // lblApePat
            // 
            lblApePat.Location = new Point(157, 121);
            lblApePat.Name = "lblApePat";
            lblApePat.Size = new Size(83, 20);
            lblApePat.TabIndex = 6;
            lblApePat.Text = "Ap. Paterno:";
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(256, 87);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(250, 23);
            txtNombres.TabIndex = 5;
            // 
            // grpUbicacion
            // 
            grpUbicacion.Controls.Add(lblCiclo);
            grpUbicacion.Controls.Add(cboCiclo);
            grpUbicacion.Controls.Add(lblTurno);
            grpUbicacion.Controls.Add(cboTurno);
            grpUbicacion.Controls.Add(btnGuardarUbicacion);
            grpUbicacion.Location = new Point(5, 285);
            grpUbicacion.Name = "grpUbicacion";
            grpUbicacion.Size = new Size(600, 80);
            grpUbicacion.TabIndex = 14;
            grpUbicacion.TabStop = false;
            grpUbicacion.Text = "Semestre y Turno";
            // 
            // lblCiclo
            // 
            lblCiclo.Location = new Point(36, 38);
            lblCiclo.Name = "lblCiclo";
            lblCiclo.Size = new Size(64, 20);
            lblCiclo.TabIndex = 0;
            lblCiclo.Text = "Semestre:";
            lblCiclo.TextAlign = ContentAlignment.TopRight;
            // 
            // cboCiclo
            // 
            cboCiclo.Location = new Point(100, 35);
            cboCiclo.Name = "cboCiclo";
            cboCiclo.Size = new Size(150, 23);
            cboCiclo.TabIndex = 1;
            cboCiclo.SelectedIndexChanged += cboCiclo_SelectedIndexChanged_1;
            // 
            // lblTurno
            // 
            lblTurno.Location = new Point(268, 35);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(50, 23);
            lblTurno.TabIndex = 2;
            lblTurno.Text = "Turno:";
            lblTurno.TextAlign = ContentAlignment.TopRight;
            // 
            // cboTurno
            // 
            cboTurno.Location = new Point(324, 35);
            cboTurno.Name = "cboTurno";
            cboTurno.Size = new Size(120, 23);
            cboTurno.TabIndex = 3;
            // 
            // btnGuardarUbicacion
            // 
            btnGuardarUbicacion.Location = new Point(520, 44);
            btnGuardarUbicacion.Name = "btnGuardarUbicacion";
            btnGuardarUbicacion.Size = new Size(75, 30);
            btnGuardarUbicacion.TabIndex = 4;
            btnGuardarUbicacion.Text = "Actualizar";
            btnGuardarUbicacion.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarUbicacion.UseVisualStyleBackColor = true;
            btnGuardarUbicacion.Click += btnGuardarUbicacion_Click_1;
            // 
            // pagePerfil
            // 
            pagePerfil.BackColor = Color.White;
            pagePerfil.Controls.Add(grbPerfil);
            pagePerfil.Location = new Point(4, 24);
            pagePerfil.Name = "pagePerfil";
            pagePerfil.Size = new Size(738, 672);
            pagePerfil.TabIndex = 2;
            pagePerfil.Text = "2. Perfil y Marketing";
            // 
            // grbPerfil
            // 
            grbPerfil.Controls.Add(cboCanal);
            grbPerfil.Controls.Add(btnGuardarPerfil);
            grbPerfil.Controls.Add(lblSituacion);
            grbPerfil.Controls.Add(lblMotivo);
            grbPerfil.Controls.Add(cboSituacion);
            grbPerfil.Controls.Add(lblCanal);
            grbPerfil.Controls.Add(cboMotivo);
            grbPerfil.Location = new Point(5, 17);
            grbPerfil.Name = "grbPerfil";
            grbPerfil.Size = new Size(600, 270);
            grbPerfil.TabIndex = 9;
            grbPerfil.TabStop = false;
            grbPerfil.Text = "Encuesta de Perfil";
            // 
            // cboCanal
            // 
            cboCanal.DropDownWidth = 250;
            cboCanal.Location = new Point(180, 40);
            cboCanal.Name = "cboCanal";
            cboCanal.Size = new Size(250, 23);
            cboCanal.TabIndex = 1;
            // 
            // btnGuardarPerfil
            // 
            btnGuardarPerfil.BackColor = Color.SteelBlue;
            btnGuardarPerfil.ForeColor = Color.White;
            btnGuardarPerfil.Location = new Point(180, 152);
            btnGuardarPerfil.Name = "btnGuardarPerfil";
            btnGuardarPerfil.Size = new Size(200, 40);
            btnGuardarPerfil.TabIndex = 8;
            btnGuardarPerfil.Text = "ACTUALIZAR PERFIL";
            btnGuardarPerfil.UseVisualStyleBackColor = false;
            btnGuardarPerfil.Click += btnGuardarPerfil_Click;
            // 
            // lblSituacion
            // 
            lblSituacion.AutoSize = true;
            lblSituacion.Location = new Point(6, 117);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(168, 15);
            lblSituacion.TabIndex = 4;
            lblSituacion.Text = "Situación Laboral Relacionada:\r\n";
            lblSituacion.TextAlign = ContentAlignment.TopRight;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(9, 80);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(160, 15);
            lblMotivo.TabIndex = 2;
            lblMotivo.Text = "Motivo de Eleccion Principal:";
            lblMotivo.TextAlign = ContentAlignment.TopRight;
            // 
            // cboSituacion
            // 
            cboSituacion.Location = new Point(180, 109);
            cboSituacion.Name = "cboSituacion";
            cboSituacion.Size = new Size(250, 23);
            cboSituacion.TabIndex = 5;
            // 
            // lblCanal
            // 
            lblCanal.AutoSize = true;
            lblCanal.Location = new Point(45, 43);
            lblCanal.Name = "lblCanal";
            lblCanal.Size = new Size(124, 15);
            lblCanal.TabIndex = 0;
            lblCanal.Text = "Canales de Captación:";
            lblCanal.TextAlign = ContentAlignment.TopRight;
            // 
            // cboMotivo
            // 
            cboMotivo.Location = new Point(180, 74);
            cboMotivo.Name = "cboMotivo";
            cboMotivo.Size = new Size(250, 23);
            cboMotivo.TabIndex = 3;
            // 
            // pageSalud
            // 
            pageSalud.BackColor = Color.White;
            pageSalud.Controls.Add(grbFichaMedica);
            pageSalud.Location = new Point(4, 24);
            pageSalud.Name = "pageSalud";
            pageSalud.Size = new Size(738, 672);
            pageSalud.TabIndex = 3;
            pageSalud.Text = "3. Ficha Médica";
            pageSalud.Click += pageSalud_Click;
            // 
            // grbFichaMedica
            // 
            grbFichaMedica.Controls.Add(lblSangre);
            grbFichaMedica.Controls.Add(btnGuardarSalud);
            grbFichaMedica.Controls.Add(txtSangre);
            grbFichaMedica.Controls.Add(lblCondiciones);
            grbFichaMedica.Controls.Add(txtSeguro);
            grbFichaMedica.Controls.Add(lblAlergias);
            grbFichaMedica.Controls.Add(txtAlergias);
            grbFichaMedica.Controls.Add(lblSeguro);
            grbFichaMedica.Controls.Add(txtCondiciones);
            grbFichaMedica.Location = new Point(5, 12);
            grbFichaMedica.Name = "grbFichaMedica";
            grbFichaMedica.Size = new Size(600, 270);
            grbFichaMedica.TabIndex = 9;
            grbFichaMedica.TabStop = false;
            // 
            // lblSangre
            // 
            lblSangre.Location = new Point(42, 19);
            lblSangre.Name = "lblSangre";
            lblSangre.Size = new Size(90, 20);
            lblSangre.TabIndex = 0;
            lblSangre.Tag = "0";
            lblSangre.Text = "Tipo de Sangre:";
            lblSangre.TextAlign = ContentAlignment.TopRight;
            // 
            // btnGuardarSalud
            // 
            btnGuardarSalud.BackColor = Color.IndianRed;
            btnGuardarSalud.ForeColor = Color.White;
            btnGuardarSalud.Location = new Point(201, 224);
            btnGuardarSalud.Name = "btnGuardarSalud";
            btnGuardarSalud.Size = new Size(176, 40);
            btnGuardarSalud.TabIndex = 8;
            btnGuardarSalud.Text = "ACTUALIZAR FICHA MÉDICA";
            btnGuardarSalud.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarSalud.UseVisualStyleBackColor = false;
            btnGuardarSalud.Click += btnGuardarSalud_Click;
            // 
            // txtSangre
            // 
            txtSangre.Location = new Point(141, 16);
            txtSangre.Name = "txtSangre";
            txtSangre.Size = new Size(100, 23);
            txtSangre.TabIndex = 1;
            // 
            // lblCondiciones
            // 
            lblCondiciones.Location = new Point(9, 150);
            lblCondiciones.Name = "lblCondiciones";
            lblCondiciones.Size = new Size(123, 23);
            lblCondiciones.TabIndex = 6;
            lblCondiciones.Text = "Condiciones Médicas:";
            lblCondiciones.TextAlign = ContentAlignment.TopRight;
            // 
            // txtSeguro
            // 
            txtSeguro.Location = new Point(141, 48);
            txtSeguro.Name = "txtSeguro";
            txtSeguro.Size = new Size(250, 23);
            txtSeguro.TabIndex = 3;
            // 
            // lblAlergias
            // 
            lblAlergias.Location = new Point(80, 89);
            lblAlergias.Name = "lblAlergias";
            lblAlergias.Size = new Size(52, 23);
            lblAlergias.TabIndex = 4;
            lblAlergias.Text = "Alergias:";
            lblAlergias.TextAlign = ContentAlignment.TopRight;
            // 
            // txtAlergias
            // 
            txtAlergias.Location = new Point(141, 86);
            txtAlergias.Multiline = true;
            txtAlergias.Name = "txtAlergias";
            txtAlergias.Size = new Size(339, 55);
            txtAlergias.TabIndex = 5;
            // 
            // lblSeguro
            // 
            lblSeguro.Location = new Point(42, 54);
            lblSeguro.Name = "lblSeguro";
            lblSeguro.Size = new Size(90, 23);
            lblSeguro.TabIndex = 2;
            lblSeguro.Text = "Seguro Médico:";
            lblSeguro.TextAlign = ContentAlignment.TopRight;
            // 
            // txtCondiciones
            // 
            txtCondiciones.Location = new Point(141, 147);
            txtCondiciones.Multiline = true;
            txtCondiciones.Name = "txtCondiciones";
            txtCondiciones.Size = new Size(339, 60);
            txtCondiciones.TabIndex = 7;
            // 
            // pageDocumentos
            // 
            pageDocumentos.BackColor = Color.White;
            pageDocumentos.Controls.Add(btnEliminarDoc);
            pageDocumentos.Controls.Add(lblNombreDoc);
            pageDocumentos.Controls.Add(txtNombreDoc);
            pageDocumentos.Controls.Add(btnAdjuntarDoc);
            pageDocumentos.Controls.Add(dgvBoletas);
            pageDocumentos.Controls.Add(btnAbrirDoc);
            pageDocumentos.Location = new Point(4, 24);
            pageDocumentos.Name = "pageDocumentos";
            pageDocumentos.Size = new Size(738, 672);
            pageDocumentos.TabIndex = 4;
            pageDocumentos.Text = "4. Boleta de Notas";
            // 
            // btnEliminarDoc
            // 
            btnEliminarDoc.BackColor = Color.Crimson;
            btnEliminarDoc.ForeColor = Color.White;
            btnEliminarDoc.Location = new Point(359, 285);
            btnEliminarDoc.Name = "btnEliminarDoc";
            btnEliminarDoc.Size = new Size(71, 25);
            btnEliminarDoc.TabIndex = 5;
            btnEliminarDoc.Text = "ELIMINAR\r\n";
            btnEliminarDoc.TextAlign = ContentAlignment.TopRight;
            btnEliminarDoc.UseVisualStyleBackColor = false;
            btnEliminarDoc.Click += btnEliminarDoc_Click;
            // 
            // lblNombreDoc
            // 
            lblNombreDoc.AutoSize = true;
            lblNombreDoc.Location = new Point(30, 30);
            lblNombreDoc.Name = "lblNombreDoc";
            lblNombreDoc.Size = new Size(142, 15);
            lblNombreDoc.TabIndex = 0;
            lblNombreDoc.Tag = "0";
            lblNombreDoc.Text = "Nombre del Documento :";
            // 
            // txtNombreDoc
            // 
            txtNombreDoc.Location = new Point(30, 48);
            txtNombreDoc.Name = "txtNombreDoc";
            txtNombreDoc.Size = new Size(250, 23);
            txtNombreDoc.TabIndex = 1;
            // 
            // btnAdjuntarDoc
            // 
            btnAdjuntarDoc.BackColor = Color.Orange;
            btnAdjuntarDoc.Location = new Point(286, 45);
            btnAdjuntarDoc.Name = "btnAdjuntarDoc";
            btnAdjuntarDoc.Size = new Size(75, 27);
            btnAdjuntarDoc.TabIndex = 2;
            btnAdjuntarDoc.Text = " SUBIR PDF";
            btnAdjuntarDoc.TextAlign = ContentAlignment.MiddleRight;
            btnAdjuntarDoc.UseVisualStyleBackColor = false;
            btnAdjuntarDoc.Click += btnAdjuntarDoc_Click;
            // 
            // dgvBoletas
            // 
            dgvBoletas.AllowUserToAddRows = false;
            dgvBoletas.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBoletas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBoletas.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBoletas.Location = new Point(30, 78);
            dgvBoletas.Name = "dgvBoletas";
            dgvBoletas.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvBoletas.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvBoletas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBoletas.Size = new Size(400, 200);
            dgvBoletas.TabIndex = 3;
            // 
            // btnAbrirDoc
            // 
            btnAbrirDoc.BackColor = Color.SteelBlue;
            btnAbrirDoc.ForeColor = Color.White;
            btnAbrirDoc.Location = new Point(30, 284);
            btnAbrirDoc.Name = "btnAbrirDoc";
            btnAbrirDoc.Size = new Size(70, 25);
            btnAbrirDoc.TabIndex = 4;
            btnAbrirDoc.Text = "VER";
            btnAbrirDoc.UseVisualStyleBackColor = false;
            btnAbrirDoc.Click += btnAbrirDoc_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1100, 700);
            Controls.Add(splitMain);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmMain";
            StartPosition = FormStartPosition.Manual;
            Text = "BD DISEÑO GRAFICO";
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            grpListado.ResumeLayout(false);
            grpListado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            tabFicha.ResumeLayout(false);
            pageIdentidad.ResumeLayout(false);
            grpApoderado.ResumeLayout(false);
            grpApoderado.PerformLayout();
            grpContacto.ResumeLayout(false);
            grpContacto.PerformLayout();
            grpDatosPersonales.ResumeLayout(false);
            grpDatosPersonales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            grpUbicacion.ResumeLayout(false);
            pagePerfil.ResumeLayout(false);
            grbPerfil.ResumeLayout(false);
            grbPerfil.PerformLayout();
            pageSalud.ResumeLayout(false);
            grbFichaMedica.ResumeLayout(false);
            grbFichaMedica.PerformLayout();
            pageDocumentos.ResumeLayout(false);
            pageDocumentos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBoletas).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvAlumnos;
        private System.Windows.Forms.Label lblTotal;
        private TabControl tabFicha;
        private TabPage pageIdentidad;
        private GroupBox grpApoderado;
        private Label lblNomApo;
        private TextBox txtNomApo;
        private Label lblCelApo;
        private TextBox txtCelApo;
        private Button btnGuardarApoderado;
        private GroupBox grpContacto;
        private Label lblCelular;
        private TextBox txtCelular;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDistrito;
        private ComboBox cboDistrito;
        private Button btnGuardarContacto;
        private GroupBox grpDatosPersonales;
        private PictureBox picFoto;
        private TextBox txtAnioIngreso;
        private Button btnNuevo;
        private Button btnGuardarBasico;
        private Button btnCargarFoto;
        private TextBox txtDNI;
        private Label label1;
        private Label lblNacimiento;
        private DateTimePicker dtpNacimiento;
        private TextBox txtApeMat;
        private Label lblDNI;
        private Label lblApeMat;
        private TextBox txtApePat;
        private Label lblNombres;
        private Label lblApePat;
        private TextBox txtNombres;
        private GroupBox grpUbicacion;
        private Label lblCiclo;
        private ComboBox cboCiclo;
        private Label lblTurno;
        private ComboBox cboTurno;
        private Button btnGuardarUbicacion;
        private TabPage pagePerfil;
        private Label lblCanal;
        private ComboBox cboCanal;
        private Label lblMotivo;
        private ComboBox cboMotivo;
        private Label lblSituacion;
        private ComboBox cboSituacion;
        private Button btnGuardarPerfil;
        private TabPage pageSalud;
        private Label lblSangre;
        private TextBox txtSangre;
        private TextBox txtSeguro;
        private TextBox txtAlergias;
        private TextBox txtCondiciones;
        private Label lblSeguro;
        private Label lblAlergias;
        private Label lblCondiciones;
        private Button btnGuardarSalud;
        private TabPage pageDocumentos;
        private Button btnEliminarDoc;
        private Label lblNombreDoc;
        private TextBox txtNombreDoc;
        private Button btnAdjuntarDoc;
        private DataGridView dgvBoletas;
        private Button btnAbrirDoc;
        private GroupBox grbPerfil;
        private GroupBox grbFichaMedica;
        private Label label2;
        private ComboBox cboSemestre;
    }
}