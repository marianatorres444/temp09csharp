using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace temp
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);
        public SerialPort ArduinoPort { get; }

        public Form1()
        {


            InitializeComponent();
            this.btndesconectar.Enabled = false;
            this.btndesconectar.BackColor = System.Drawing.Color.Gray;
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM3";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btnconectar.Click += btnconectar_Click;
        }
        public void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
        }
        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirTxt), dato);
                }
                catch
                {
                    System.Console.WriteLine("Error");
                }  
            }
            else
            {
                lbTemperatura.Text = dato;
            }
                
        }

        private void btnconectar_Click(object sender, EventArgs e)
        {
            btnconectar.Enabled = false;
            btndesconectar.Enabled = true;
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }
                if (int.TryParse(tblimite.Text, out int temperaturaLimit))
                {
                    string LimiteString = temperaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numericos en el limite de temperatura", "Error del valor ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lbconexion.Text = "Conexion OK";
                lbconexion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {

                MessageBox.Show("Configure el puerto de comunicacion correcto o desconecte", "Error de puerto de comunicacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btndesconectar_Click(object sender, EventArgs e)
        {
            btnconectar.Enabled = true;
            btndesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lbconexion.Text = "Desconectado";
            lbconexion.ForeColor= System.Drawing.Color.Red;
            lbTemperatura.Text = "00.00";
        }
    }
}
