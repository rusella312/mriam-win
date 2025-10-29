using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EstructurasDeDatosU2.Colas;

namespace EstructurasDeDatosU2.Forms
{
    public partial class FormJuegoCoches : Form
    {
        private Queue<Coche> lineaDePintura;
        private Random random;
        private List<string> coloresPosibles;
        private int proximoIdCoche;
        private int carrosPintados;
        private DateTime inicioJuego;
        private System.Windows.Forms.Timer timerJuego;
        private System.Windows.Forms.Timer timerTiempo;
        private string colorSolicitado;
        private string colorSeleccionado;

        // Controles de la interfaz
        private Panel panelCola;
        private Panel panelPaleta;
        private Label lblColorSolicitado;
        private Label lblCarrosPintados;
        private Label lblTiempoTranscurrido;
        private Label lblEstado;
        private Button btnPintar;
        private List<PictureBox> cochesEnCola;

        public FormJuegoCoches()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Juego Pintar Coches - Línea de Pintura";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Inicializar variables
            lineaDePintura = new Queue<Coche>();
            random = new Random();
            coloresPosibles = new List<string> { "Rojo", "Azul", "Verde", "Negro", "Blanco", "Plata" };
            proximoIdCoche = 1;
            carrosPintados = 0;
            inicioJuego = DateTime.Now;
            cochesEnCola = new List<PictureBox>();

            // Panel principal
            Panel panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = Color.LightGray
            };

            // Título
            Label lblTitulo = new Label
            {
                Text = "JUEGO DE PINTAR COCHES",
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 50,
                Dock = DockStyle.Top
            };

            // Panel de información del juego
            Panel panelInfo = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            lblCarrosPintados = new Label
            {
                Text = "Carros Pintados: 0",
                Location = new Point(10, 10),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblTiempoTranscurrido = new Label
            {
                Text = "Tiempo: 00:00",
                Location = new Point(10, 35),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblColorSolicitado = new Label
            {
                Text = "Color a Pintar: -",
                Location = new Point(200, 10),
                Size = new Size(200, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            lblEstado = new Label
            {
                Text = "Estado: Listo para iniciar juego",
                Location = new Point(200, 35),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Italic)
            };

            panelInfo.Controls.AddRange(new Control[] { lblCarrosPintados, lblTiempoTranscurrido, lblColorSolicitado, lblEstado });

            // Panel de la cola de coches
            Panel panelColaContainer = new Panel
            {
                Height = 200,
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblCola = new Label
            {
                Text = "LÍNEA DE PINTURA (FIFO)",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(200, 20)
            };

            panelCola = new Panel
            {
                Location = new Point(10, 40),
                Size = new Size(850, 140),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow
            };

            panelColaContainer.Controls.Add(lblCola);
            panelColaContainer.Controls.Add(panelCola);

            // Panel de paleta de colores
            Panel panelPaletaContainer = new Panel
            {
                Height = 150,
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblPaleta = new Label
            {
                Text = "PALETA DE COLORES - Haz clic para seleccionar",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(400, 20)
            };

            panelPaleta = new Panel
            {
                Location = new Point(10, 40),
                Size = new Size(850, 80),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Crear botones de colores
            CrearBotonesColores();

            panelPaletaContainer.Controls.Add(lblPaleta);
            panelPaletaContainer.Controls.Add(panelPaleta);

            // Panel de controles
            Panel panelControles = new Panel
            {
                Height = 60,
                Dock = DockStyle.Bottom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightBlue
            };

            btnPintar = new Button
            {
                Text = "PINTAR COCHE",
                Size = new Size(150, 40),
                Location = new Point(350, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightGreen,
                Enabled = false
            };
            btnPintar.Click += BtnPintar_Click;

            Button btnIniciar = new Button
            {
                Text = "INICIAR JUEGO",
                Size = new Size(150, 40),
                Location = new Point(50, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightCoral
            };
            btnIniciar.Click += BtnIniciar_Click;

            Button btnSalir = new Button
            {
                Text = "SALIR",
                Size = new Size(100, 40),
                Location = new Point(750, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightGray
            };
            btnSalir.Click += BtnSalir_Click;

            panelControles.Controls.AddRange(new Control[] { btnIniciar, btnPintar, btnSalir });

            // Agregar controles al panel principal
            panelPrincipal.Controls.Add(panelControles);
            panelPrincipal.Controls.Add(panelPaletaContainer);
            panelPrincipal.Controls.Add(panelColaContainer);
            panelPrincipal.Controls.Add(panelInfo);
            panelPrincipal.Controls.Add(lblTitulo);

            this.Controls.Add(panelPrincipal);

            // Configurar timers
            ConfigurarTimers();
        }

        private void ConfigurarTimers()
        {
            // Configurar timer para agregar coches cada 20 segundos
            timerJuego = new System.Windows.Forms.Timer();
            timerJuego.Interval = 20000; // 20 segundos
            timerJuego.Tick += TimerJuego_Tick;

            // Configurar timer para actualizar tiempo transcurrido
            timerTiempo = new System.Windows.Forms.Timer();
            timerTiempo.Interval = 1000; // 1 segundo
            timerTiempo.Tick += TimerTiempo_Tick;
        }

        private void CrearBotonesColores()
        {
            panelPaleta.Controls.Clear();
            int x = 10;
            int y = 10;

            foreach (string color in coloresPosibles)
            {
                Button btnColor = new Button
                {
                    Text = color,
                    Size = new Size(120, 50),
                    Location = new Point(x, y),
                    Font = new Font("Arial", 9, FontStyle.Bold),
                    Tag = color
                };

                // Asignar color de fondo según el nombre
                switch (color.ToLower())
                {
                    case "rojo":
                        btnColor.BackColor = Color.Red;
                        btnColor.ForeColor = Color.White;
                        break;
                    case "azul":
                        btnColor.BackColor = Color.Blue;
                        btnColor.ForeColor = Color.White;
                        break;
                    case "verde":
                        btnColor.BackColor = Color.Green;
                        btnColor.ForeColor = Color.White;
                        break;
                    case "negro":
                        btnColor.BackColor = Color.Black;
                        btnColor.ForeColor = Color.White;
                        break;
                    case "blanco":
                        btnColor.BackColor = Color.White;
                        btnColor.ForeColor = Color.Black;
                        break;
                    case "plata":
                        btnColor.BackColor = Color.Silver;
                        btnColor.ForeColor = Color.Black;
                        break;
                }

                btnColor.Click += BtnColor_Click;
                panelPaleta.Controls.Add(btnColor);

                x += 130;
                if (x > 700)
                {
                    x = 10;
                    y += 60;
                }
            }
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn != null)
                {
                    colorSeleccionado = btn.Tag.ToString();

                    // Resaltar el botón seleccionado
                    foreach (Control control in panelPaleta.Controls)
                    {
                        if (control is Button)
                        {
                            Button b = control as Button;
                            b.FlatStyle = FlatStyle.Standard;
                        }
                    }
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.Yellow;

                    // Habilitar botón pintar si hay coches en la cola
                    if (btnPintar != null)
                    {
                        btnPintar.Enabled = lineaDePintura.Count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar color: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (timerJuego != null)
                {
                    if (timerJuego.Enabled)
                    {
                        // Pausar juego
                        timerJuego.Stop();
                        if (timerTiempo != null) timerTiempo.Stop();
                        if (btnPintar != null) btnPintar.Enabled = false;
                        if (lblEstado != null) lblEstado.Text = "Estado: Juego pausado";
                    }
                    else
                    {
                        // Iniciar juego
                        inicioJuego = DateTime.Now;
                        timerJuego.Start();
                        if (timerTiempo != null) timerTiempo.Start();
                        if (lblEstado != null) lblEstado.Text = "Estado: Juego en progreso";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar/pausar juego: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPintar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lineaDePintura.Count == 0)
                {
                    MessageBox.Show("No hay coches en la cola para pintar.", "Cola Vacía", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrEmpty(colorSeleccionado))
                {
                    MessageBox.Show("Debe seleccionar un color de la paleta.", "Color No Seleccionado", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verificar si el color es correcto
                Coche cocheEnFrente = lineaDePintura.Peek();
                if (colorSeleccionado == colorSolicitado)
                {
                    // Color correcto - eliminar coche de la cola
                    lineaDePintura.Dequeue();
                    carrosPintados++;
                    if (lblCarrosPintados != null)
                        lblCarrosPintados.Text = $"Carros Pintados: {carrosPintados}";

                    // Verificar si se pintaron 3 carros para acelerar el juego
                    if (carrosPintados % 3 == 0 && timerJuego != null && timerJuego.Interval > 5000)
                    {
                        timerJuego.Interval = Math.Max(5000, timerJuego.Interval - 2000);
                        if (lblEstado != null)
                            lblEstado.Text = $"Estado: ¡Velocidad aumentada! Intervalo: {timerJuego.Interval / 1000}s";
                    }

                    MessageBox.Show($"¡Correcto! Coche #{cocheEnFrente.Id} pintado exitosamente.", 
                        "¡Éxito!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Color incorrecto. El coche necesita ser pintado de {colorSolicitado}, no de {colorSeleccionado}.", 
                        "Color Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Limpiar selección
                colorSeleccionado = "";
                foreach (Control control in panelPaleta.Controls)
                {
                    if (control is Button)
                    {
                        Button b = control as Button;
                        b.FlatStyle = FlatStyle.Standard;
                    }
                }
                if (btnPintar != null) btnPintar.Enabled = false;

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al pintar coche: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            try
            {
                if (timerJuego != null) timerJuego.Stop();
                if (timerTiempo != null) timerTiempo.Stop();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al salir: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimerJuego_Tick(object sender, EventArgs e)
        {
            try
            {
                // Verificar si el juego debe terminar (5 coches en cola)
                if (lineaDePintura.Count >= 5)
                {
                    if (timerJuego != null) timerJuego.Stop();
                    if (timerTiempo != null) timerTiempo.Stop();
                    if (btnPintar != null) btnPintar.Enabled = false;

                    TimeSpan tiempoTotal = DateTime.Now - inicioJuego;
                    MessageBox.Show($"¡JUEGO TERMINADO!\n\n" +
                        $"Record Obtenido:\n" +
                        $"Carros pintados: {carrosPintados}\n" +
                        $"Tiempo total: {tiempoTotal.Minutes}:{tiempoTotal.Seconds:D2}\n\n" +
                        $"¡La línea de pintura está llena!", 
                        "Fin del Juego", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (lblEstado != null) lblEstado.Text = "Estado: Juego terminado - Línea llena";
                    return;
                }

                // Agregar nuevo coche
                colorSolicitado = coloresPosibles[random.Next(coloresPosibles.Count)];
                Coche nuevoCoche = new Coche(proximoIdCoche++, colorSolicitado);
                lineaDePintura.Enqueue(nuevoCoche);

                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en el timer del juego: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimerTiempo_Tick(object sender, EventArgs e)
        {
            try
            {
                if (lblTiempoTranscurrido != null)
                {
                    TimeSpan tiempoTranscurrido = DateTime.Now - inicioJuego;
                    lblTiempoTranscurrido.Text = $"Tiempo: {tiempoTranscurrido.Minutes:D2}:{tiempoTranscurrido.Seconds:D2}";
                }
            }
            catch (Exception ex)
            {
                // Error silencioso para el timer de tiempo
            }
        }

        private void ActualizarInterfaz()
        {
            try
            {
                if (panelCola == null || cochesEnCola == null || lineaDePintura == null) return;

                // Limpiar coches existentes
                foreach (PictureBox coche in cochesEnCola)
                {
                    if (coche != null && panelCola.Controls.Contains(coche))
                    {
                        panelCola.Controls.Remove(coche);
                    }
                }
                cochesEnCola.Clear();

                // Mostrar coches en la cola
                int x = 10;
                int y = 10;
                int contador = 0;

                foreach (Coche coche in lineaDePintura)
                {
                    PictureBox picCoche = new PictureBox
                    {
                        Size = new Size(80, 50),
                        Location = new Point(x, y),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.LightBlue
                    };

                    // Crear etiqueta para mostrar ID y color
                    Label lblCoche = new Label
                    {
                        Text = $"#{coche.Id}\n{coche.Color}",
                        Size = new Size(78, 48),
                        Location = new Point(1, 1),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Arial", 8, FontStyle.Bold),
                        BackColor = Color.Transparent
                    };

                    picCoche.Controls.Add(lblCoche);

                    // Resaltar el primer coche (el que se está pintando)
                    if (contador == 0)
                    {
                        picCoche.BackColor = Color.Yellow;
                        picCoche.BorderStyle = BorderStyle.Fixed3D;
                    }

                    panelCola.Controls.Add(picCoche);
                    cochesEnCola.Add(picCoche);

                    x += 90;
                    if (x > 750)
                    {
                        x = 10;
                        y += 60;
                    }
                    contador++;
                }

                // Actualizar información del color solicitado
                if (lblColorSolicitado != null)
                {
                    if (lineaDePintura.Count > 0)
                    {
                        lblColorSolicitado.Text = $"Color a Pintar: {colorSolicitado}";
                        lblColorSolicitado.ForeColor = ObtenerColorDesdeNombre(colorSolicitado);
                    }
                    else
                    {
                        lblColorSolicitado.Text = "Color a Pintar: -";
                        lblColorSolicitado.ForeColor = Color.Black;
                    }
                }

                // Actualizar estado
                if (lblEstado != null)
                {
                    if (lineaDePintura.Count >= 5)
                    {
                        lblEstado.Text = "Estado: ¡Línea llena! Juego terminado";
                        lblEstado.ForeColor = Color.Red;
                    }
                    else if (timerJuego != null && timerJuego.Enabled)
                    {
                        lblEstado.Text = $"Estado: Juego en progreso - {lineaDePintura.Count}/5 coches";
                        lblEstado.ForeColor = Color.DarkBlue;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar interfaz: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Color ObtenerColorDesdeNombre(string nombreColor)
        {
            switch (nombreColor.ToLower())
            {
                case "rojo": return Color.Red;
                case "azul": return Color.Blue;
                case "verde": return Color.Green;
                case "negro": return Color.Black;
                case "blanco": return Color.White;
                case "plata": return Color.Silver;
                default: return Color.Black;
            }
        }
    }
}