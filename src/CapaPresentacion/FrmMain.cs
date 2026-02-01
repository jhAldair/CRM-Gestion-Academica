using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmMain : Form
    {
        private N_Alumno nAlumno = new N_Alumno();
        private N_Maestros nMaestros = new N_Maestros();
        private N_Boletas nBoletas = new N_Boletas();

        private int _idAlumnoSeleccionado = 0; // Variable global para saber a quién se edita

        // Variable temporal para guardar la ruta del archivo que el usuario seleccionó en su PC
        private string _rutaFotoTemporal = "";

        public FrmMain()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarCombos();
            CargarPadron(null,null);


            txtDNI.MaxLength = 8;
        }

        // --- CONFIGURACIÓN INICIAL ---
        private void ConfigurarGrid()
        {
            dgvAlumnos.Columns.Clear();
            dgvAlumnos.AutoGenerateColumns = false;

            // GRID LIGERO: ID, DNI, Nombre, Estado
            dgvAlumnos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdAlumno", Visible = false });
            dgvAlumnos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DNI", HeaderText = "DNI", Width = 80 });
            dgvAlumnos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreCompleto", HeaderText = "Apellidos y Nombres", Width = 220 });

            // Columna Estado Personalizada
            var colEstado = new DataGridViewTextBoxColumn { DataPropertyName = "Estado", HeaderText = "Estado", Width = 80 };
            colEstado.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAlumnos.Columns.Add(colEstado);
        }

        private void CargarCombos()
        {
            // Tab Contacto
            cboDistrito.DataSource = nMaestros.ListarDistritos();
            cboDistrito.DisplayMember = "Nombre"; cboDistrito.ValueMember = "IdDistrito";
            cboDistrito.SelectedIndex = -1;

            // Tab Perfil
            cboCanal.DataSource = nMaestros.ListarCanales();
            cboCanal.DisplayMember = "Nombre"; cboCanal.ValueMember = "IdCanal";
            cboCanal.SelectedIndex = -1;

            cboMotivo.DataSource = nMaestros.ListarMotivos();
            cboMotivo.DisplayMember = "Descripcion"; cboMotivo.ValueMember = "IdMotivo";
            cboMotivo.SelectedIndex = -1;

            cboSituacion.DataSource = nMaestros.ListarSituaciones();
            cboSituacion.DisplayMember = "Nombre"; cboSituacion.ValueMember = "IdSituacion";
            cboSituacion.SelectedIndex = -1;

            // Tab Ubicación (Ciclos desde BD, Turnos manual)
            cboCiclo.DataSource = nMaestros.ListarCiclos();
            cboCiclo.DisplayMember = "Nombre"; cboCiclo.ValueMember = "IdCiclo";
            cboCiclo.SelectedIndex = -1;

            cboSemestre.DataSource = nMaestros.ListarCiclos();
            cboSemestre.DisplayMember = "Nombre";
            cboSemestre.ValueMember = "IdCiclo";
            cboSemestre.SelectedIndex = -1; // Arranca vacío

            cboTurno.Items.AddRange(new string[] { "Diurno", "Nocturno" });
        }

        private void CargarPadron(string busqueda = null, int? idCiclo = null)
        {
            try
            {
                List<AlumnoResumen> lista = nAlumno.ListarPadron(busqueda, idCiclo);
                dgvAlumnos.DataSource = lista;
                lblTotal.Text = $"Registros: {lista.Count}";
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void CargarBoletas()
        {
            if (_idAlumnoSeleccionado > 0)
            {
                var lista = nBoletas.Listar(_idAlumnoSeleccionado);
                dgvBoletas.DataSource = lista;

                // Ocultar columnas técnicas
                if (dgvBoletas.Columns["RutaArchivo"] != null) dgvBoletas.Columns["RutaArchivo"].Visible = false;
                if (dgvBoletas.Columns["IdAlumno"] != null) dgvBoletas.Columns["IdAlumno"].Visible = false;
                if (dgvBoletas.Columns["IdBoleta"] != null) dgvBoletas.Columns["IdBoleta"].Visible = false;

                // Ajustar anchos
                if (dgvBoletas.Columns["NombreDocumento"] != null) dgvBoletas.Columns["NombreDocumento"].Width = 250;
            }
        }

        // --- EVENTOS DE SELECCIÓN ---
        private void dgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Obtener ID de la grilla 
                var itemResumen = (AlumnoResumen)dgvAlumnos.Rows[e.RowIndex].DataBoundItem;
                _idAlumnoSeleccionado = itemResumen.IdAlumno;

                // 2. Ir a la BD a traer la ficha  completa
                AlumnoFichaCompleta ficha = nAlumno.ObtenerPorId(_idAlumnoSeleccionado);

                if (ficha != null)
                {
                    LlenarFormulario(ficha);
                    tabFicha.Enabled = true;
                    CargarBoletas(); // Cargar documentos asociados
                }
                else
                {
                    MessageBox.Show("No se pudo cargar la información del alumno.");
                }
            }
        }
        //evento : Adjuntar PDF
        private void btnAdjuntarDoc_Click(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0) { MessageBox.Show("Seleccione un alumno."); return; }
            if (string.IsNullOrWhiteSpace(txtNombreDoc.Text)) { MessageBox.Show("Escriba un nombre para el documento."); return; }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos PDF|*.pdf"; // Filtro estricto para PDF

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string mensaje;
                bool exito = nBoletas.SubirArchivo(_idAlumnoSeleccionado, txtNombreDoc.Text, ofd.FileName, out mensaje);

                if (exito)
                {
                    MessageBox.Show("Documento guardado correctamente.");
                    txtNombreDoc.Clear();
                    CargarBoletas(); // Refrescar grilla
                }
                else
                {
                    MessageBox.Show("Error: " + mensaje);
                }
            }
        }

        // Evento: Abrir PDF (Visualizar)
        private void btnAbrirDoc_Click(object sender, EventArgs e)
        {
            if (dgvBoletas.SelectedRows.Count > 0)
            {
                // Obtener la ruta oculta en la grilla
                string ruta = dgvBoletas.SelectedRows[0].Cells["RutaArchivo"].Value.ToString();

                if (File.Exists(ruta))
                {
                    //Process.Start para que Windows decida con qué abrir el PDF (Chrome, Adobe, Edge)
                    // Esto evita tener que programar un visor complejo dentro de la app.
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = ruta,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex) { MessageBox.Show("No se pudo abrir el archivo: " + ex.Message); }
                }
                else
                {
                    MessageBox.Show("El archivo no se encuentra en la ruta guardada. ¿Quizás se borró?", "Error de Archivo");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un documento de la lista.");
            }
        }

        private void LlenarFormulario(AlumnoFichaCompleta f)
        {
            // Identidad
            txtDNI.Text = f.DNI;
            txtDNI.Enabled = false; // Bloqueo
            txtDNI.BackColor = Color.WhiteSmoke;

            txtNombres.Text = f.Nombres;
            txtApePat.Text = f.ApellidoPaterno;
            txtApeMat.Text = f.ApellidoMaterno;
            dtpNacimiento.Value = f.FechaNacimiento;
            txtAnioIngreso.Text = f.AnioIngreso.ToString();

            // Foto con FileStream
            CargarImagenSegura(f.RutaFoto);
            _rutaFotoTemporal = f.RutaFoto;

            // Contacto
            txtCelular.Text = f.Celular;
            txtCorreo.Text = f.Correo;
            cboDistrito.SelectedValue = f.IdDistrito; // Si viene 0, no selecciona nada (correcto)

            // Ubicación
            cboCiclo.SelectedValue = f.IdCiclo;
            cboCanal.SelectedValue = f.NombreApo;
            cboTurno.Text = f.Turno;

            // Perfil
            cboCanal.SelectedValue = f.IdCanal;
            cboMotivo.SelectedValue = f.IdMotivo;
            cboSituacion.SelectedValue = f.IdSituacion;

            // Apoderado
            txtNomApo.Text = f.NombreApo;
            txtCelApo.Text = f.CelularApo;

            // Salud
            txtSangre.Text = f.TipoSangre;
            txtSeguro.Text = f.SeguroMedico;
            txtAlergias.Text = f.Alergias;
            txtCondiciones.Text = f.Condiciones;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Si busco por texto, ignora el ciclo
            cboSemestre.SelectedIndex = -1; // Limpiamos visualmente el combo
            CargarPadron(txtBuscar.Text.Trim(), null);
        }

        // 1. BOTÓN NUEVO (Prepara el formulario para crear)
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _idAlumnoSeleccionado = 0;
            _rutaFotoTemporal = ""; // Limpiamos la ruta temporal
            LimpiarFormularios();

            // Desbloquear DNI para escritura
            txtDNI.Enabled = true;
            txtDNI.BackColor = Color.White;
            txtDNI.Focus();
        }

        private void LimpiarFormularios()
        {
            txtDNI.Clear(); txtNombres.Clear(); txtApePat.Clear(); txtApeMat.Clear(); txtAnioIngreso.Clear();
            dtpNacimiento.Value = DateTime.Now;

            // Limpiar PictureBox
            if (picFoto.Image != null) picFoto.Image.Dispose();
            picFoto.Image = null;

            // Limpiar otros tabs...
            cboCiclo.SelectedIndex = -1; cboTurno.SelectedIndex = -1;
            txtCelular.Clear(); txtCorreo.Clear(); cboDistrito.SelectedIndex = -1;
            txtNomApo.Clear(); txtCelApo.Clear();
            cboCanal.SelectedIndex = -1; cboMotivo.SelectedIndex = -1; cboSituacion.SelectedIndex = -1;
            txtSangre.Clear(); txtSeguro.Clear(); txtAlergias.Clear(); txtCondiciones.Clear();
        }

        
        // 2. SUBIR FOTO (Usa FileStream para no bloquear)
        private void btnCargarFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Visualizamos la imagen sin bloquear el archivo original
                CargarImagenSegura(ofd.FileName);

                // Guardamos la ruta en la variable temporal para enviarla al guardar
                _rutaFotoTemporal = ofd.FileName;
            }
        }

        // Método auxiliar reutilizable
        private void CargarImagenSegura(string ruta)
        {
            // Liberar memoria de la imagen anterior si existe
            if (picFoto.Image != null) picFoto.Image.Dispose();
            picFoto.Image = null;

            if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
            {
                try
                {
                    //FILESTREAM:
                    // Abre el archivo, lo carga en memoria y lo CIERRA inmediatamente.
                    using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
                    {
                        picFoto.Image = Image.FromStream(fs);
                    }
                }
                catch
                {
                    // Si falla (archivo corrupto), no hacemos nada o ponemos imagen default
                }
            }
        }
        // 3. GUARDAR (CREATE)
        private void btnGuardarBasico_Click(object sender, EventArgs e)
        {
            try
            {
                // Determinar si es Edición o Nuevo
                bool esEdicion = _idAlumnoSeleccionado > 0;

                Alumno obj = new Alumno
                {
                    IdAlumno = _idAlumnoSeleccionado,
                    DNI = txtDNI.Text.Trim(),
                    ApellidoPaterno = txtApePat.Text.Trim().ToUpper(),
                    ApellidoMaterno = txtApeMat.Text.Trim().ToUpper(),
                    Nombres = txtNombres.Text.Trim(),
                    FechaNacimiento = dtpNacimiento.Value,
                    // Enviamos la ruta temporal. La capa de negocio la copiará y renombrará.
                    RutaFoto = _rutaFotoTemporal,
                    AnioIngreso = int.Parse(txtAnioIngreso.Text.Trim())
                };

                string mensaje;
                bool resultado = nAlumno.GuardarFichaIdentidad(obj, esEdicion, out mensaje);

                if (resultado)
                {
                    MessageBox.Show("Ficha guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresca la lista para ver al nuevo alumno
                    CargarPadron("");

                    // Si fue registro nuevo, limpia para el siguiente
                    if (!esEdicion)
                    {
                        btnNuevo_Click(null, null);
                    }
                }
                else
                {
                    MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // --- GUARDAR: CONTACTO ---
        private void btnGuardarContacto_Click(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0) { MessageBox.Show("Seleccione un alumno."); return; }

            var obj = new AlumnoContacto
            {
                IdAlumno = _idAlumnoSeleccionado,
                Celular = txtCelular.Text,
                CorreoPersonal = txtCorreo.Text,
                IdDistrito = (int)(cboDistrito.SelectedValue ?? 0)
            };

            string msg;
            if (nAlumno.ActualizarContacto(obj, out msg)) MessageBox.Show("Contacto actualizado.");
            else MessageBox.Show(msg);
        }

        // --- GUARDAR: PERFIL ---
        private void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0) return;
            var obj = new AlumnoPerfil
            {
                IdAlumno = _idAlumnoSeleccionado,
                IdCanalCaptacion = (int)(cboCanal.SelectedValue ?? 0),
                IdMotivoIngreso = (int)(cboMotivo.SelectedValue ?? 0),
                IdSituacionLaboral = (int)(cboSituacion.SelectedValue ?? 0),
            };

            string msg;
            if (nAlumno.ActualizarPerfil(obj, out msg)) MessageBox.Show("Perfil actualizado.");
            else MessageBox.Show(msg);
        }

       

        private void dgvAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardarSalud_Click(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un alumno primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var obj = new FichaMedica
            {
                IdAlumno = _idAlumnoSeleccionado,
                TipoSangre = txtSangre.Text.Trim(),
                SeguroMedico = txtSeguro.Text.Trim(),
                Alergias = txtAlergias.Text.Trim(),
                CondicionesMedicas = txtCondiciones.Text.Trim()
            };

            string mensaje;
            if (nAlumno.ActualizarFichaMedica(obj, out mensaje))
            {
                MessageBox.Show("Ficha Médica actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al actualizar: " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnEliminarDoc_Click(object sender, EventArgs e)
        {
            // 1. Validación: ¿Hay algo seleccionado?
            if (dgvBoletas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione el documento que desea eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Confirmación de Seguridad
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este documento?\nEsta acción no se puede deshacer.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    // 3. Obtener ID oculto en la grilla
                    int idBoleta = Convert.ToInt32(dgvBoletas.SelectedRows[0].Cells["IdBoleta"].Value);

                    // 4. Llamar al Negocio
                    if (nBoletas.EliminarBoleta(idBoleta))
                    {
                        MessageBox.Show("Documento eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 5. REFRESCO OBLIGATORIO
                        CargarBoletas();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al procesar: " + ex.Message);
                }
            }
        }

        private void pageSalud_Click(object sender, EventArgs e)
        {

        }

        private void splitMain_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDNI_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarUbicacion_Click_1(object sender, EventArgs e)
        {
            // 1. Validación de Seguridad: ¿Hay alumno seleccionado?
            if (_idAlumnoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un alumno primero de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validación de Datos: Evitar el error de Nulos
            // Usamos el operador '?? 0' -> Si es null, usa 0.
            int idCicloSeleccionado = (int)(cboCiclo.SelectedValue ?? 0);
            string turnoSeleccionado = cboTurno.Text;

            // Si el ciclo es 0 o el turno está vacío, detenemos el proceso
            if (idCicloSeleccionado == 0 || string.IsNullOrWhiteSpace(turnoSeleccionado))
            {
                MessageBox.Show("Debe seleccionar obligatoriamente un Ciclo y un Turno.", "Faltan Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. Crear el objeto con datos seguros
                var obj = new UbicacionAcademica
                {
                    IdAlumno = _idAlumnoSeleccionado,
                    IdCiclo = idCicloSeleccionado,
                    Turno = turnoSeleccionado
                };

                // 4. Llamar a la Capa de Negocio
                string msg;
                if (nAlumno.ActualizarUbicacion(obj, out msg))
                {
                    MessageBox.Show("Ubicación académica actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo guardar: " + msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnGuardarContacto_Click_1(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0) { MessageBox.Show("Seleccione un alumno."); return; }

            var obj = new AlumnoContacto
            {
                IdAlumno = _idAlumnoSeleccionado,
                Celular = txtCelular.Text,
                CorreoPersonal = txtCorreo.Text,
                IdDistrito = (int)(cboDistrito.SelectedValue ?? 0)
            };

            string msg;
            if (nAlumno.ActualizarContacto(obj, out msg)) MessageBox.Show("Contacto actualizado.");
            else MessageBox.Show(msg);

        }

        private void btnGuardarApoderado_Click_1(object sender, EventArgs e)
        {
            if (_idAlumnoSeleccionado == 0) return;
            string msg;
            if (nAlumno.AsignarApoderado(_idAlumnoSeleccionado, txtNomApo.Text, txtCelApo.Text, out msg))
                MessageBox.Show("Apoderado asignado.");
            else MessageBox.Show(msg);

        }

        private void cboCiclo_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void lblCelular_Click(object sender, EventArgs e)
        {

        }

        private void pageIdentidad_Click(object sender, EventArgs e)
        {

        }

        private void cboSemestre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSemestre.SelectedIndex != -1 && cboSemestre.ValueMember != "")
            {
                // Estrategia: Si filtro por ciclo, limpio la búsqueda de texto
                txtBuscar.Clear();

                int idCiclo = (int)cboSemestre.SelectedValue;
                CargarPadron(null, idCiclo);
            }
        }
    }
}