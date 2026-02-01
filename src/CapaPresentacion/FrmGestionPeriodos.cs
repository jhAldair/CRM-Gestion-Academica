using CapaEntidad;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmGestionPeriodos : Form
    {
        private N_Periodos nPeriodos = new N_Periodos();
        private N_Alumno nAlumno = new N_Alumno(); 
        public FrmGestionPeriodos()
        {
            InitializeComponent();
            ConfigurarGridMigracion();
            ConfigurarGridActas();
            CargarEstadoActual();
        }

        private void ConfigurarGridMigracion()
        {
            dgvPropuesta.AutoGenerateColumns = false;
            DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
            colCheck.HeaderText = "Sel."; colCheck.Name = "colCheck"; colCheck.DataPropertyName = "Seleccionado"; colCheck.Width = 40;
            dgvPropuesta.Columns.Add(colCheck);
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DNI", HeaderText = "DNI", Width = 80 });
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreCompleto", HeaderText = "Alumno", Width = 250 });
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CicloOrigen", HeaderText = "Ciclo Anterior", Width = 120 });

            var colDestino = new DataGridViewTextBoxColumn { DataPropertyName = "NombreCicloDestino", HeaderText = ">>> SUGERENCIA", Width = 150 };
            colDestino.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            colDestino.DefaultCellStyle.ForeColor = Color.Green;
            dgvPropuesta.Columns.Add(colDestino);

            // Ocultos
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdAlumno", Visible = false });
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdCicloDestino", Visible = false });
            dgvPropuesta.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TurnoSugerido", Visible = false });
        }

        // [NUEVO] Configuración para el Cierre de Actas
        private void ConfigurarGridActas()
        {
            dgvActas.AutoGenerateColumns = false;
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdAlumno", Visible = false });
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DNI", HeaderText = "DNI", Width = 80, ReadOnly = true });
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreCompleto", HeaderText = "Alumno", Width = 250, ReadOnly = true });
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ciclo", HeaderText = "Ciclo", Width = 100, ReadOnly = true });
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Turno", HeaderText = "Turno", Width = 80, ReadOnly = true });

            // COLUMNA COMBOBOX PARA CONDICIÓN (EDITABLE)
            DataGridViewComboBoxColumn colCondicion = new DataGridViewComboBoxColumn();
            colCondicion.HeaderText = "Condición Final";
            colCondicion.Name = "colCondicion";
            colCondicion.DataPropertyName = "CondicionCierre"; // Enlace a propiedad
            colCondicion.Items.AddRange("Aprobado", "Desaprobado", "Retirado");
            colCondicion.Width = 120;
            colCondicion.FlatStyle = FlatStyle.Flat;
            dgvActas.Columns.Add(colCondicion);

            // COLUMNA TEXTO PARA OBSERVACIÓN (EDITABLE)
            dgvActas.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Observaciones",
                HeaderText = "Observaciones (Opcional)",
                Width = 200
            });
        }

        private void CargarEstadoActual()
        {
            Periodo actual = nPeriodos.ObtenerEstadoActual();

            if (actual != null)
            {
                lblEstadoActual.Text = $"ACTIVO: {actual.Codigo} ({(actual.TipoSemestre == 1 ? "IMPARES" : "PARES")})";
                lblEstadoActual.ForeColor = Color.SeaGreen;

                // Si hay periodo, habilitamos el Tab de Actas
                pageActas.Parent = tabGestion; // Mostrar Tab
                CargarPropuesta();
                btnMostrarApertura.Enabled = false;
                grpApertura.Visible = false;
            }
            else
            {
                lblEstadoActual.Text = "SIN PERIODO ACTIVO (Sistema en Espera)";
                lblEstadoActual.ForeColor = Color.IndianRed;

                // Si no hay periodo, oculta o deshabilita el Tab de Actas
                // pageActas.Parent = null; // Truco para ocultar TabPage
                btnMostrarApertura.Enabled = true;
                dgvPropuesta.DataSource = null;
                dgvActas.DataSource = null;
            }
        }

        //  LÓGICA DE APERTURA Y MIGRACIÓN 
        private void CargarPropuesta() { try { dgvPropuesta.DataSource = nPeriodos.ObtenerPropuesta(); lblInfoMigracion.Text = $"Se encontraron {dgvPropuesta.Rows.Count} alumnos."; } catch { } }
        private void btnMostrarApertura_Click(object sender, EventArgs e) { grpApertura.Visible = true; txtNombrePeriodo.Focus(); }
        private void btnCancelarApertura_Click(object sender, EventArgs e) { grpApertura.Visible = false; }

        private void btnConfirmarApertura_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePeriodo.Text)) { MessageBox.Show("Ingrese un nombre"); return; }
            int tipo = rdoImpar.Checked ? 1 : (rdoPar.Checked ? 2 : 0);
            if (tipo == 0) { MessageBox.Show("Seleccione tipo"); return; }
            string msg;
            if (nPeriodos.Aperturar(txtNombrePeriodo.Text, tipo, out msg)) { MessageBox.Show("Aperturado"); CargarEstadoActual(); } else MessageBox.Show(msg);
        }

        private void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvPropuesta.Rows) row.Cells["colCheck"].Value = chkSeleccionarTodos.Checked;
        }

        private void btnProcesarMigracion_Click(object sender, EventArgs e)
        {
            if (dgvPropuesta.Rows.Count == 0) return;
            int cont = 0;
            foreach (DataGridViewRow row in dgvPropuesta.Rows)
            {
                if (Convert.ToBoolean(row.Cells["colCheck"].Value ?? false))
                {
                    var item = (PropuestaPromocion)row.DataBoundItem;
                    var obj = new UbicacionAcademica { IdAlumno = item.IdAlumno, IdCiclo = item.IdCicloDestino, Turno = item.TurnoSugerido };
                    string dummy;
                    if (nAlumno.ActualizarUbicacion(obj, out dummy)) cont++;
                }
            }
            if (cont > 0) { MessageBox.Show($"Migrados {cont} alumnos."); CargarPropuesta(); }
        }

        // LÓGICA DE CIERRE DE ACTAS (TAB 2)

        private void btnRefrescarActas_Click(object sender, EventArgs e)
        {
            // Cargar datos frescos de la BD (Borrador)
            try
            {
                var lista = nPeriodos.ObtenerActaBorrador();
                dgvActas.DataSource = lista;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar actas: " + ex.Message); }
        }

        private void btnGuardarBorrador_Click(object sender, EventArgs e)
        {
            if (dgvActas.Rows.Count == 0) return;

            int guardados = 0;
            // Recorremos la grilla y guarda fila por fila
            // Nota: En un sistema masivo se usaría TVP, aquí iteramos por simplicidad
            foreach (DataGridViewRow row in dgvActas.Rows)
            {
                // Obtenemos el objeto bindeado
                var item = (AlumnoActa)row.DataBoundItem;

                // NOTA IMPORTANTE: Al ser editable, el DataBoundItem se actualiza solo con lo que escribe el usuario,
                // PERO para el ComboBox a veces hay que leer la celda directamente si el binding no refrescó.

                string condicion = row.Cells["colCondicion"].Value?.ToString();
                string obs = row.Cells[6].Value?.ToString(); // Índice de Observaciones

                if (nPeriodos.GuardarAvanceActa(item.IdAlumno, condicion, obs))
                {
                    guardados++;
                }
            }
            MessageBox.Show($"Se guardaron cambios en {guardados} registros.", "Borrador Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrarCiclo_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("ADVERTENCIA CRÍTICA:\n\nEstá a punto de CERRAR DEFINITIVAMENTE el periodo.\n- Se guardarán los cambios.\n- Se borraran todas los ciclos actu.\n- Los alumnos pasarán a 'En Espera'.\n\n¿Desea continuar?", "Confirmar Cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                string msg;
                if (nPeriodos.Cerrar(out msg))
                {
                    MessageBox.Show("Periodo CERRADO exitosamente.", "Ciclo Finalizado");
                    // Limpiar grids visualmente
                    dgvActas.DataSource = null;
                    dgvPropuesta.DataSource = null;
                    CargarEstadoActual(); // Se actualizará a "SIN PERIODO"
                }
                else
                {
                    MessageBox.Show("Error al cerrar: " + msg, "Error");
                }
            }
        }

        private void rdoPar_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblTipo_Click(object sender, EventArgs e)
        {

        }

        private void lblInfoMigracion_Click(object sender, EventArgs e)
        {

        }
    }
}
