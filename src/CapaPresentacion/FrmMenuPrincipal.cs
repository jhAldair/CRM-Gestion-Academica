using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices; // 1. LIBRERÍA NECESARIA
using Timer = System.Windows.Forms.Timer;

namespace CapaPresentacion
{
    public partial class FrmMenuPrincipal : Form
    {
        private Form formularioActivo = null;
        private Button botonActual = null;

        // Controles para la bienvenida (Hora y Fecha)
        private Label lblHora;
        private Label lblFecha;
        private PictureBox picLogoCentral;
        private Timer timerReloj;
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            ConfigurarBienvenida(); // <--- Inicia la pantalla bonita
            // 2. CONECTAR EL EVENTO DE MOVER
            this.pnlHeader.MouseDown += new MouseEventHandler(MoverVentana);
            // Si tu etiqueta se llama lblTitulo o lblTituloApp, asegúrate de conectarla también:
            if (this.Controls.Find("lblTitulo", true).Length > 0)
                this.Controls.Find("lblTitulo", true)[0].MouseDown += new MouseEventHandler(MoverVentana);


        }
        // 3. LÓGICA DE ARRASTRE (Nativa de Windows)
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void MoverVentana(object sender, MouseEventArgs e)
        {
            // Solo permite mover con clic izquierdo
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }

        // DISEÑO DE LA PANTALLA DE INICIO (BIENVENIDA
        private void ConfigurarBienvenida()
        {
            // 1. Configurar el Timer para el reloj
            timerReloj = new Timer();
            timerReloj.Interval = 1000; // Cada 1 segundo
            timerReloj.Tick += (s, e) =>
            {
                if (lblHora != null) lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
                if (lblFecha != null) lblFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy");
            };
            timerReloj.Start();

            // 2. Etiqueta de la HORA (Grande)
            lblHora = new Label();
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
            lblHora.Font = new Font("Segoe UI", 60F, FontStyle.Regular); // Letra grande
            lblHora.ForeColor = Color.DimGray;
            lblHora.AutoSize = true;
            // centra dinámicamente (se ajusta si cambias el tamaño de ventana)
            lblHora.Anchor = AnchorStyles.None;

            // 3. Etiqueta de la FECHA 
            lblFecha = new Label();
            lblFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy");
            lblFecha.Font = new Font("Segoe UI", 20F, FontStyle.Regular);
            lblFecha.ForeColor = Color.SlateGray; // Un azul grisáceo elegante
            lblFecha.AutoSize = true;
            lblFecha.Anchor = AnchorStyles.None;

            // 4. Logo Central (Opcional, busca uno en tus recursos)
            // Si no tienes imagen aún, puedes comentar esta sección
            //picLogoCentral = new PictureBox();
            // picLogoCentral.Image = Properties.Resources.logo_carrera; // <--- Descomenta si tienes logo
            //picLogoCentral.SizeMode = PictureBoxSizeMode.Zoom;
            //picLogoCentral.Size = new Size(150, 150);
            //picLogoCentral.Anchor = AnchorStyles.None;

            // 5. Agregarlos al Panel
            pnlContenedor.Controls.Add(lblHora);
            pnlContenedor.Controls.Add(lblFecha);
            // pnlContenedor.Controls.Add(picLogoCentral); 

            // 6. Centrar manualmente la primera vez
            CentrarControlesBienvenida();

            // Re-centrar si cambian el tamaño de la ventana
            pnlContenedor.Resize += (s, e) => CentrarControlesBienvenida();
        }

        private void CentrarControlesBienvenida()
        {
            if (lblHora == null) return;

            int centroX = pnlContenedor.Width / 2;
            int centroY = pnlContenedor.Height / 2;

            // Posicionamos al medio
            lblHora.Location = new Point(centroX - (lblHora.Width / 2), centroY - 40);
            lblFecha.Location = new Point(centroX - (lblFecha.Width / 2), centroY + 70); // Debajo de la hora

            // Si hubiera logo, iría arriba de la hora
            if (picLogoCentral != null)
                picLogoCentral.Location = new Point(centroX - (picLogoCentral.Width / 2), centroY - 200);
        }

        // LA LÓGICA DE EMPOTRADO (EL TRUCO DE MAGIA)
        private void AbrirFormularioHijo(Form childForm, object btnSender)
        {
            // 1. Si hay un formulario abierto, lo cerramos para liberar memoria
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            // 2. Efecto visual: Resaltar el botón seleccionado
            ActivarBoton(btnSender);

            formularioActivo = childForm;

            // 3. Configuración para que se comporte como un control, no como ventana
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill; // Llenar todo el panel

            // 4. Agregarlo al Panel Contenedor
            pnlContenedor.Controls.Add(childForm);
            pnlContenedor.Tag = childForm; // Guardar referencia

            // 5. Mostrarlo
            childForm.BringToFront();
            childForm.Show();

            // Cambiar título de la ventana principal (Opcional)
            //lblTitulo.Text = childForm.Text;
        }

        // Método auxiliar para cambiar colores de botones
        private void ActivarBoton(object btnSender)
        {
            if (btnSender != null)
            {
                // Desactivar el anterior (volver a color original)
                if (botonActual != null)
                {
                    botonActual.BackColor = Color.FromArgb(45, 45, 48); // Color oscuro original
                    botonActual.ForeColor = Color.White;
                    botonActual.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                }

                // Activar el nuevo (Color más claro o de acento)
                botonActual = (Button)btnSender;
                botonActual.BackColor = Color.FromArgb(60, 60, 65); // Un gris un poco más claro
                botonActual.ForeColor = Color.White;
                botonActual.Font = new Font("Segoe UI", 10F, FontStyle.Bold); // Un poco más grande
            }
        }

        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMain(), sender);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmReportes(), sender);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAdministrar_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmGestionPeriodos(), sender);
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }


}

