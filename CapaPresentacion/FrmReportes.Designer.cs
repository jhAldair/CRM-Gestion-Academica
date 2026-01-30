using System.ComponentModel;

namespace CapaPresentacion
{
    partial class FrmReportes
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
            pnlKPIs = new Panel();
            cardRiesgo = new Panel();
            lblRiesgoVal = new Label();
            lblRiesgoTit = new Label();
            cardEmpleo = new Panel();
            lblEmpleoVal = new Label();
            lblEmpleoTit = new Label();
            cardTotal = new Panel();
            lblTotalVal = new Label();
            lblTotalTit = new Label();
            pnlToolbar = new Panel();
            lblSeleccion = new Label();
            cboReportes = new ComboBox();
            btnConsultar = new Button();
            btnExportar = new Button();
            dgvReporte = new DataGridView();
            pnlKPIs.SuspendLayout();
            cardRiesgo.SuspendLayout();
            cardEmpleo.SuspendLayout();
            cardTotal.SuspendLayout();
            pnlToolbar.SuspendLayout();
            ((ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // pnlKPIs
            // 
            pnlKPIs.Controls.Add(cardRiesgo);
            pnlKPIs.Controls.Add(cardEmpleo);
            pnlKPIs.Controls.Add(cardTotal);
            pnlKPIs.Dock = DockStyle.Top;
            pnlKPIs.Location = new Point(0, 0);
            pnlKPIs.Name = "pnlKPIs";
            pnlKPIs.Padding = new Padding(20);
            pnlKPIs.Size = new Size(1000, 100);
            pnlKPIs.TabIndex = 2;
            // 
            // cardRiesgo
            // 
            cardRiesgo.BackColor = Color.White;
            cardRiesgo.BorderStyle = BorderStyle.FixedSingle;
            cardRiesgo.Controls.Add(lblRiesgoVal);
            cardRiesgo.Controls.Add(lblRiesgoTit);
            cardRiesgo.Location = new Point(460, 10);
            cardRiesgo.Name = "cardRiesgo";
            cardRiesgo.Size = new Size(200, 80);
            cardRiesgo.TabIndex = 0;
            // 
            // lblRiesgoVal
            // 
            lblRiesgoVal.AutoSize = true;
            lblRiesgoVal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblRiesgoVal.ForeColor = Color.IndianRed;
            lblRiesgoVal.Location = new Point(10, 30);
            lblRiesgoVal.Name = "lblRiesgoVal";
            lblRiesgoVal.Size = new Size(38, 37);
            lblRiesgoVal.TabIndex = 0;
            lblRiesgoVal.Text = "...";
            // 
            // lblRiesgoTit
            // 
            lblRiesgoTit.AutoSize = true;
            lblRiesgoTit.ForeColor = Color.Gray;
            lblRiesgoTit.Location = new Point(10, 10);
            lblRiesgoTit.Name = "lblRiesgoTit";
            lblRiesgoTit.Size = new Size(90, 15);
            lblRiesgoTit.TabIndex = 1;
            lblRiesgoTit.Text = "Alertas Médicas";
            // 
            // cardEmpleo
            // 
            cardEmpleo.BackColor = Color.White;
            cardEmpleo.BorderStyle = BorderStyle.FixedSingle;
            cardEmpleo.Controls.Add(lblEmpleoVal);
            cardEmpleo.Controls.Add(lblEmpleoTit);
            cardEmpleo.Location = new Point(240, 10);
            cardEmpleo.Name = "cardEmpleo";
            cardEmpleo.Size = new Size(200, 80);
            cardEmpleo.TabIndex = 1;
            // 
            // lblEmpleoVal
            // 
            lblEmpleoVal.AutoSize = true;
            lblEmpleoVal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblEmpleoVal.ForeColor = Color.SeaGreen;
            lblEmpleoVal.Location = new Point(10, 30);
            lblEmpleoVal.Name = "lblEmpleoVal";
            lblEmpleoVal.Size = new Size(38, 37);
            lblEmpleoVal.TabIndex = 0;
            lblEmpleoVal.Text = "...";
            // 
            // lblEmpleoTit
            // 
            lblEmpleoTit.AutoSize = true;
            lblEmpleoTit.ForeColor = Color.Gray;
            lblEmpleoTit.Location = new Point(10, 10);
            lblEmpleoTit.Name = "lblEmpleoTit";
            lblEmpleoTit.Size = new Size(107, 15);
            lblEmpleoTit.TabIndex = 1;
            lblEmpleoTit.Text = "Trabajan en Diseño";
            // 
            // cardTotal
            // 
            cardTotal.BackColor = Color.White;
            cardTotal.BorderStyle = BorderStyle.FixedSingle;
            cardTotal.Controls.Add(lblTotalVal);
            cardTotal.Controls.Add(lblTotalTit);
            cardTotal.Location = new Point(20, 10);
            cardTotal.Name = "cardTotal";
            cardTotal.Size = new Size(200, 80);
            cardTotal.TabIndex = 2;
            // 
            // lblTotalVal
            // 
            lblTotalVal.AutoSize = true;
            lblTotalVal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalVal.ForeColor = Color.SteelBlue;
            lblTotalVal.Location = new Point(10, 30);
            lblTotalVal.Name = "lblTotalVal";
            lblTotalVal.Size = new Size(38, 37);
            lblTotalVal.TabIndex = 0;
            lblTotalVal.Text = "...";
            // 
            // lblTotalTit
            // 
            lblTotalTit.AutoSize = true;
            lblTotalTit.ForeColor = Color.Gray;
            lblTotalTit.Location = new Point(10, 10);
            lblTotalTit.Name = "lblTotalTit";
            lblTotalTit.Size = new Size(96, 15);
            lblTotalTit.TabIndex = 1;
            lblTotalTit.Text = "Total Estudiantes";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(lblSeleccion);
            pnlToolbar.Controls.Add(cboReportes);
            pnlToolbar.Controls.Add(btnConsultar);
            pnlToolbar.Controls.Add(btnExportar);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 100);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1000, 60);
            pnlToolbar.TabIndex = 1;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(20, 20);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(94, 15);
            lblSeleccion.TabIndex = 0;
            lblSeleccion.Text = "Tipo de Reporte:";
            // 
            // cboReportes
            // 
            cboReportes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReportes.Location = new Point(130, 17);
            cboReportes.Name = "cboReportes";
            cboReportes.Size = new Size(250, 23);
            cboReportes.TabIndex = 1;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.AliceBlue;
            btnConsultar.Location = new Point(400, 15);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(120, 30);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Generar Vista";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.MediumSeaGreen;
            btnExportar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(600, 15);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(160, 30);
            btnExportar.TabIndex = 3;
            btnExportar.Text = " EXPORTAR A EXCEL";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.BackgroundColor = Color.WhiteSmoke;
            dgvReporte.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(230, 230, 230);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dgvReporte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReporte.Dock = DockStyle.Fill;
            dgvReporte.EnableHeadersVisualStyles = false;
            dgvReporte.Location = new Point(0, 160);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.Size = new Size(1000, 490);
            dgvReporte.TabIndex = 0;
            // 
            // FrmReportes
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1000, 650);
            Controls.Add(dgvReporte);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlKPIs);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Módulo de Reportes";
            pnlKPIs.ResumeLayout(false);
            cardRiesgo.ResumeLayout(false);
            cardRiesgo.PerformLayout();
            cardEmpleo.ResumeLayout(false);
            cardEmpleo.PerformLayout();
            cardTotal.ResumeLayout(false);
            cardTotal.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Panel pnlKPIs; 
        private System.Windows.Forms.Panel cardTotal, cardEmpleo, cardRiesgo, pnlToolbar;
        private System.Windows.Forms.Label lblTotalTit, lblTotalVal;
        private System.Windows.Forms.Label lblEmpleoTit, lblEmpleoVal;
        private System.Windows.Forms.Label lblRiesgoTit, lblRiesgoVal;
        private System.Windows.Forms.Label lblSeleccion;

        private System.Windows.Forms.ComboBox cboReportes;
        private System.Windows.Forms.Button btnConsultar, btnExportar;
        private System.Windows.Forms.DataGridView dgvReporte;

        
    }
}