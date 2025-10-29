using System;
using System.Drawing;
using System.Windows.Forms;

namespace EstructurasDeDatosU2.Forms
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Estructuras de Datos - Menú Principal";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Panel principal
            Panel panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.LightSteelBlue
            };

            // Título principal
            Label lblTitulo = new Label
            {
                Text = "ESTRUCTURAS DE DATOS - UNIDAD 2",
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60,
                Dock = DockStyle.Top
            };

            // Subtítulo
            Label lblSubtitulo = new Label
            {
                Text = "Seleccione el tipo de estructura de datos a trabajar:",
                Font = new Font("Arial", 12, FontStyle.Italic),
                ForeColor = Color.DarkSlateGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Dock = DockStyle.Top
            };

            // Panel de botones
            Panel panelBotones = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(50)
            };

            // Botón Listas
            Button btnListas = new Button
            {
                Text = "LISTAS",
                Size = new Size(200, 60),
                Location = new Point(50, 50),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.LightGreen,
                ForeColor = Color.DarkGreen
            };
            btnListas.Click += BtnListas_Click;

            // Botón Pilas
            Button btnPilas = new Button
            {
                Text = "PILAS",
                Size = new Size(200, 60),
                Location = new Point(300, 50),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.LightCoral,
                ForeColor = Color.DarkRed
            };
            btnPilas.Click += BtnPilas_Click;

            // Botón Colas - Consola
            Button btnColasConsola = new Button
            {
                Text = "COLAS (CONSOLA)",
                Size = new Size(200, 60),
                Location = new Point(50, 150),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.LightYellow,
                ForeColor = Color.DarkOrange
            };
            btnColasConsola.Click += BtnColasConsola_Click;

            // Botón Banco (Windows Form)
            Button btnBanco = new Button
            {
                Text = "VENTANILLA DE BANCO\n(Windows Form)",
                Size = new Size(200, 60),
                Location = new Point(300, 150),
                Font = new Font("Arial", 11, FontStyle.Bold),
                BackColor = Color.LightBlue,
                ForeColor = Color.DarkBlue
            };
            btnBanco.Click += BtnBanco_Click;

            // Botón Juego Coches (Windows Form)
            Button btnJuegoCoches = new Button
            {
                Text = "JUEGO PINTAR COCHES\n(Windows Form)",
                Size = new Size(200, 60),
                Location = new Point(175, 250),
                Font = new Font("Arial", 11, FontStyle.Bold),
                BackColor = Color.LightPink,
                ForeColor = Color.DarkMagenta
            };
            btnJuegoCoches.Click += BtnJuegoCoches_Click;

            // Botón Salir
            Button btnSalir = new Button
            {
                Text = "SALIR",
                Size = new Size(120, 40),
                Location = new Point(240, 350),
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.LightGray,
                ForeColor = Color.DarkSlateGray
            };
            btnSalir.Click += BtnSalir_Click;

            // Agregar controles al panel de botones
            panelBotones.Controls.AddRange(new Control[] 
            { 
                btnListas, btnPilas, btnColasConsola, btnBanco, btnJuegoCoches, btnSalir 
            });

            // Agregar controles al panel principal
            panelPrincipal.Controls.Add(panelBotones);
            panelPrincipal.Controls.Add(lblSubtitulo);
            panelPrincipal.Controls.Add(lblTitulo);

            this.Controls.Add(panelPrincipal);
        }

        private void BtnListas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Para acceder a los ejercicios de Listas, ejecute el programa en modo consola:\n\n" +
                "dotnet run console", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnPilas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Para acceder a los ejercicios de Pilas, ejecute el programa en modo consola:\n\n" +
                "dotnet run console", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnColasConsola_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Para acceder a los ejercicios de Colas en consola, ejecute:\n\n" +
                "dotnet run console", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBanco_Click(object sender, EventArgs e)
        {
            // Abrir formulario del banco
            FormBanco formBanco = new FormBanco();
            formBanco.ShowDialog();
        }

        private void BtnJuegoCoches_Click(object sender, EventArgs e)
        {
            // Abrir formulario del juego de coches
            FormJuegoCoches formJuego = new FormJuegoCoches();
            formJuego.ShowDialog();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
