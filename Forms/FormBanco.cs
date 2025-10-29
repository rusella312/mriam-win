using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EstructurasDeDatosU2.Colas;

namespace EstructurasDeDatosU2.Forms
{
    public partial class FormBanco : Form
    {
        private Queue<Cliente> filaDeClientes;
        private int proximoTurno;
        private DataGridView dgvCola;
        private TextBox txtNombre;
        private ComboBox cmbTipoMovimiento;
        private Button btnAgregar;
        private Button btnAtender;
        private Button btnSalir;
        private Label lblFrente;
        private Label lblFinal;
        private Label lblEstado;

        public FormBanco()
        {
            InitializeComponent();
            filaDeClientes = new Queue<Cliente>();
            proximoTurno = 1;
        }

        private void InitializeComponent()
        {
            this.Text = "Ventanilla de Banco - Gestión de Cola";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Panel principal
            Panel panelPrincipal = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            // Título
            Label lblTitulo = new Label
            {
                Text = "SIMULADOR DE VENTANILLA DE BANCO",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Dock = DockStyle.Top
            };

            // Panel de entrada de datos
            Panel panelEntrada = new Panel
            {
                Height = 120,
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblNombre = new Label
            {
                Text = "Nombre del Cliente:",
                Location = new Point(10, 20),
                Size = new Size(120, 20)
            };

            txtNombre = new TextBox
            {
                Location = new Point(140, 18),
                Size = new Size(200, 25)
            };

            Label lblTipo = new Label
            {
                Text = "Tipo de Movimiento:",
                Location = new Point(10, 50),
                Size = new Size(120, 20)
            };

            cmbTipoMovimiento = new ComboBox
            {
                Location = new Point(140, 48),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoMovimiento.Items.AddRange(new string[] { "Pago de servicio", "Depósito", "Retiro", "Consulta", "Transferencia", "Apertura de cuenta" });

            btnAgregar = new Button
            {
                Text = "Agregar a la Cola",
                Location = new Point(360, 18),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen
            };
            btnAgregar.Click += BtnAgregar_Click;

            btnAtender = new Button
            {
                Text = "Atender en Ventanilla",
                Location = new Point(360, 48),
                Size = new Size(120, 30),
                BackColor = Color.LightCoral
            };
            btnAtender.Click += BtnAtender_Click;

            panelEntrada.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblTipo, cmbTipoMovimiento, btnAgregar, btnAtender });

            // Panel de estado
            Panel panelEstado = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblFrente = new Label
            {
                Text = "Frente: [Vacío]",
                Location = new Point(10, 10),
                Size = new Size(200, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblFinal = new Label
            {
                Text = "Final: [Vacío]",
                Location = new Point(10, 30),
                Size = new Size(200, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblEstado = new Label
            {
                Text = "Estado: Listo para operaciones",
                Location = new Point(250, 20),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Italic),
                ForeColor = Color.DarkGreen
            };

            panelEstado.Controls.AddRange(new Control[] { lblFrente, lblFinal, lblEstado });

            // DataGridView para mostrar la cola
            dgvCola = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dgvCola.Columns.Add("Turno", "Turno");
            dgvCola.Columns.Add("Nombre", "Nombre");
            dgvCola.Columns.Add("Tipo", "Tipo de Movimiento");
            dgvCola.Columns.Add("HoraLlegada", "Hora de Llegada");

            // Panel de botones
            Panel panelBotones = new Panel
            {
                Height = 50,
                Dock = DockStyle.Bottom
            };

            btnSalir = new Button
            {
                Text = "Salir del Sistema",
                Size = new Size(120, 35),
                Location = new Point(650, 8),
                BackColor = Color.LightGray
            };
            btnSalir.Click += BtnSalir_Click;

            panelBotones.Controls.Add(btnSalir);

            // Agregar controles al panel principal
            panelPrincipal.Controls.Add(dgvCola);
            panelPrincipal.Controls.Add(panelEstado);
            panelPrincipal.Controls.Add(panelEntrada);
            panelPrincipal.Controls.Add(lblTitulo);

            this.Controls.Add(panelPrincipal);
            this.Controls.Add(panelBotones);

            // Configurar el ComboBox
            if (cmbTipoMovimiento.Items.Count > 0)
                cmbTipoMovimiento.SelectedIndex = 0;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre del cliente no puede estar vacío.", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTipoMovimiento.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un tipo de movimiento.", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear nuevo cliente
                Cliente nuevoCliente = new Cliente(proximoTurno, txtNombre.Text.Trim(), 
                    cmbTipoMovimiento.SelectedItem.ToString());

                // Agregar a la cola
                filaDeClientes.Enqueue(nuevoCliente);

                // Mostrar confirmación
                MessageBox.Show($"SE AGREGA UN CLIENTE AL FINAL DE LA COLA\n\n" +
                    $"Número de turno: {nuevoCliente.Turno}\n" +
                    $"Nombre: {nuevoCliente.Nombre}\n" +
                    $"Tipo: {nuevoCliente.TipoMovimiento}\n" +
                    $"Hora de llegada: {nuevoCliente.HoraLlegada:HH:mm:ss}", 
                    "Cliente Agregado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Actualizar interfaz
                ActualizarInterfaz();
                proximoTurno++;

                // Limpiar campos
                txtNombre.Clear();
                cmbTipoMovimiento.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar cliente: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAtender_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que la cola no esté vacía
                if (filaDeClientes.Count == 0)
                {
                    MessageBox.Show("No hay clientes en la cola para atender.", "Cola Vacía", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Atender cliente (FIFO)
                Cliente clienteAtendido = filaDeClientes.Dequeue();

                // Calcular tiempo de espera
                TimeSpan tiempoEspera = DateTime.Now - clienteAtendido.HoraLlegada;

                // Mostrar información del cliente atendido
                MessageBox.Show($"CLIENTE ATENDIDO\n\n" +
                    $"Turno: {clienteAtendido.Turno}\n" +
                    $"Nombre: {clienteAtendido.Nombre}\n" +
                    $"Tipo: {clienteAtendido.TipoMovimiento}\n" +
                    $"Hora de llegada: {clienteAtendido.HoraLlegada:HH:mm:ss}\n\n" +
                    $"TIEMPO DE ESPERA EN LA COLA: {tiempoEspera.TotalSeconds:F0} segundos", 
                    "Cliente Atendido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Actualizar interfaz
                ActualizarInterfaz();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al atender cliente: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ActualizarInterfaz()
        {
            // Actualizar DataGridView
            dgvCola.Rows.Clear();
            
            foreach (Cliente cliente in filaDeClientes)
            {
                dgvCola.Rows.Add(
                    cliente.Turno,
                    cliente.Nombre,
                    cliente.TipoMovimiento,
                    cliente.HoraLlegada.ToString("HH:mm:ss")
                );
            }

            // Actualizar etiquetas de estado
            if (filaDeClientes.Count == 0)
            {
                lblFrente.Text = "Frente: [Vacío]";
                lblFinal.Text = "Final: [Vacío]";
                lblEstado.Text = "Estado: Cola vacía - Listo para recibir clientes";
                lblEstado.ForeColor = Color.DarkGreen;
            }
            else
            {
                var primerCliente = filaDeClientes.Peek();
                var ultimoCliente = filaDeClientes.Last();
                
                lblFrente.Text = $"Frente: [Turno {primerCliente.Turno}]";
                lblFinal.Text = $"Final: [Turno {ultimoCliente.Turno}]";
                lblEstado.Text = $"Estado: {filaDeClientes.Count} cliente(s) en cola";
                lblEstado.ForeColor = Color.DarkBlue;
            }
        }
    }
}
