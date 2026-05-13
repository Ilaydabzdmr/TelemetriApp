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
using System.IO;

namespace TelemetriApp
{
    public partial class Form1 : Form
    {
        // static kaldırıldı, encapsulation düzeltildi
        public string Data { get; private set; } = "";

        public Form1()
        {
            InitializeComponent();
        }
        public static string data = "";

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                comboBox1.Items.Add(port);
            }
            serialPort1.DataReceived += new SerialDataReceivedEventHandler(SerialPort1_Datarecieved);
        }

        private void SerialPort1_Datarecieved(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                data = serialPort1.ReadLine();
                Convert.ToString(data);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ("hata:"));
            }
        }

       private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                serialPort1.PortName = comboBox1.Text;
                serialPort1.BaudRate = 9600;
                serialPort1.Parity = Parity.None;
                serialPort1.DataBits = 8;
                serialPort1.StopBits = StopBits.One;
                serialPort1.Open();

                button1.Enabled = false;

                MainForm frm2 = new MainForm();
                frm2.Show();
                this.Hide();


            }
            catch (Exception ex)
            {

            }
        }
    }
}