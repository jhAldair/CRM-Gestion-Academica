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
    public partial class FrmReportes : Form
    {
        private N_Reportes nReportes = new N_Reportes();

        public FrmReportes()
        {
            InitializeComponent();
            CargarComboReportes();
            CargarKPIsSimulados();
        }

        private void CargarComboReportes()
        {
            cboReportes.Items.Clear();
            cboReportes.Items.Add(new CboItem { Value = 1, Text = "1. Padrón General Completo" });
            cboReportes.Items.Add(new CboItem { Value = 2, Text = "2. Reporte de Empleabilidad (Éxito)" });
            cboReportes.Items.Add(new CboItem { Value = 3, Text = "3. Distribución Geográfica (Distritos)" });
            cboReportes.SelectedIndex = 0;
        }

        private void CargarKPIsSimulados()
        {
            lblTotalVal.Text = "-";
            lblEmpleoVal.Text = "-";
            lblRiesgoVal.Text = "-";
        }
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cboReportes.SelectedItem == null) return;

            // CboItem es accesible globalmente
            int tipo = ((CboItem)cboReportes.SelectedItem).Value;

            try
            {
                DataTable dt = nReportes.ObtenerReporte(tipo);
                dgvReporte.DataSource = null;

                // 2. BORRAMOS las columnas físicas que se crearon para el reporte anterior
                dgvReporte.Columns.Clear();

                // 3. Asignamos la nueva data 
                dgvReporte.DataSource = dt;
               if (tipo == 1) lblTotalVal.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar. Genere un reporte primero.", "Aviso");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo CSV (Excel)|*.csv";
            sfd.FileName = "Reporte_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Cabeceras
                    string[] columnNames = new string[dgvReporte.Columns.Count];
                    for (int i = 0; i < dgvReporte.Columns.Count; i++)
                        columnNames[i] = dgvReporte.Columns[i].HeaderText;

                    sb.AppendLine(string.Join(";", columnNames));

                    // Filas
                    foreach (DataGridViewRow row in dgvReporte.Rows)
                    {
                        string[] cells = new string[dgvReporte.Columns.Count];
                        for (int i = 0; i < dgvReporte.Columns.Count; i++)
                        {
                            string val = row.Cells[i].Value?.ToString() ?? "";
                            val = val.Replace(";", ",").Replace("\n", " ");
                            cells[i] = val;
                        }
                        sb.AppendLine(string.Join(";", cells));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Archivo guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message, "Error");
                }
            }
        }

        
    }
}
