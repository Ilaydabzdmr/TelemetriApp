using CircularProgressBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TelemetriApp
{
    public partial class MainForm : BaseForm
    {
        private int a; // Initialize a with 1
        private int b = 0;
        private Timer timer;

        public MainForm()
        {
            InitializeComponent();
            // Create and configure timer
            timer = new Timer();
            timer.Interval = 250; // 250 ms interval, you can adjust this as needed
            timer.Tick += Timer_Tick;
            timer.Start();
            // Load data from file
            // LoadDataFromFile();

        }
        ///////////////////////////_TİMER_FONK_///////////////////////////////////
        private async void Timer_Tick(object sender, EventArgs e)
        {
            await Data_send();
        }
        //////////////////////////////////////////////////////////////////////////

        private bool isFirstWrite = true;
        private async Task Data_send()
        {
            try
            {
                b = GetNewValueForb();
                DateTime myDateValue = DateTime.Now;


                ///////////////////////////////_DATA_/////////////////////////////////////////////////////////////
                string[] value = Form1.data.Split('/');

                int x = Convert.ToInt32(value[0]);
                int y = Convert.ToInt32(value[1]) / 100;
                int z = Convert.ToInt32(value[2]) / 100;
                int k = Convert.ToInt32(value[3]) / 100;

                progressBar1.Value = Convert.ToInt32(x);
                progressBar1.Text = x + "km/h";
                //textBox1.Text = value1;
                circularProgressBar4.Value = Convert.ToInt32(y);
                circularProgressBar4.Text = y + "V";
                // textBox2.Text = value2;
                circularProgressBar2.Value = Convert.ToInt32(z);
                circularProgressBar2.Text = z + "°C";
                // textBox3.Text = value3;
                circularProgressBar5.Value = Convert.ToInt32(k);
                circularProgressBar5.Text = k + "%";

                // textBox4.Text = value4;
                ////////////////////////////////////////////////////////////////////////////////////////////////////
                ///////////////////////////////_KAYIT(!)_////////////////////////////////////////////////////////
                if (isFirstWrite)
                {
                    // Başlık satırını yaz
                    using (StreamWriter sw = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + a + ".txt", true))
                    {
                        await sw.WriteLineAsync("Time;Speed;Voltage;Temperature;Remaining Energy");
                        // a = GetNewValueForA();
                    }
                    isFirstWrite = false; // Artık başlık satırının yazıldığını belirt
                }

                // Verileri dosyaya yaz
                using (StreamWriter sw = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + a + ".txt", true))
                {
                    await sw.WriteLineAsync(b + ";" + x + ";" + y + ";" + z + ";" + k);
                }
                /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            }
            catch (Exception)
            {

               
            }

            
        }
        private int GetNewValueForb()
        {
            return b + 250;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                GetNewValueForA();
                DateTime myDateValue = DateTime.Now;

                
                //pictureBox2.Image = Resources.greenpng;

                //label5.Text = myDateValue.ToString("HH/mm/ss");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "hata");
            }

        }
        private int GetNewValueForA()
        {
            return a += 1;
        }

      
    }
}