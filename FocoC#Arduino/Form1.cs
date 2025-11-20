using System.IO.Ports;
namespace FocoC_Arduino
{
    public partial class Form1 : Form
    {
        SerialPort miPuertoArduino;
        public Form1()
        {
            InitializeComponent();
            miPuertoArduino = new SerialPort();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Buscamos los puertos disponibles en la PC (ej. COM3, COM4)
            string[] puertosDisponibles = SerialPort.GetPortNames();

            // Los agregamos al ComboBox para que el usuario elija
            cmbPuertos.Items.AddRange(puertosDisponibles);

            // Si hay puertos, seleccionamos el primero por defecto
            if (cmbPuertos.Items.Count > 0)
            {
                cmbPuertos.SelectedIndex = 0;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                // Configuramos el puerto con la opción seleccionada
                miPuertoArduino.PortName = cmbPuertos.Text;
                miPuertoArduino.BaudRate = 9600; // Debe coincidir con el Arduino

                // Abrimos la conexión
                miPuertoArduino.Open();

                MessageBox.Show("Conexión Exitosa");
                btnConectar.Enabled = false; // Desactivamos el botón para no reconectar
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al conectar: " + error.Message);
            }
        }

        private void btnOn_Click(object sender, EventArgs e)
        {
            picEstado.Image = Properties.Resources.F_ON;
            textBox1.Text = "El foco esta encendido";
            if (miPuertoArduino.IsOpen)
            {
                miPuertoArduino.Write("1"); // Señal al Arduino

                // AGREGA ESTA LÍNEA:
               // Accedemos a los recursos usando Properties.Resources.NombreDeTuImagen
             picEstado.Image = Properties.Resources.F_ON;
            }
        }

        private void btnOff_Click(object sender, EventArgs e)
        {
            picEstado.Image = Properties.Resources.F_Off;
            textBox1.Text = "El foco esta apagado";
            if (miPuertoArduino.IsOpen)
            {
                miPuertoArduino.Write("0"); // Señal al Arduino

               // AGREGA ESTA LÍNEA:
             picEstado.Image = Properties.Resources.F_Off;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (miPuertoArduino.IsOpen)
            {
                miPuertoArduino.Close();
            }
        }
    }
}
