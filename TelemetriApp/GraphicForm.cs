using CircularProgressBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TelemetriApp
{
    public partial class GraphicForm : BaseForm
    {
        private Timer timer;
        public GraphicForm()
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

        private async void Timer_Tick(object sender, EventArgs e)
        {
            await Data_send();
        }

        private async Task Data_send()
        {
            try
            {

                DateTime myDateValue = DateTime.Now;


                ///////////////////////////////_DATA_/////////////////////////////////////////////////////////////
                string[] value = Form1.data.Split('/');

                int x = Convert.ToInt32(value[0]);
                int y = Convert.ToInt32(value[1]) / 100;
                int z = Convert.ToInt32(value[2]) / 100;
                int k = Convert.ToInt32(value[3]) / 100;

                ////////////////////////////////////////////////////////////////////////////////////////////////////

                /////////////////////////////////////_GRAFİKÇEVİRMELER_//////////////////////////////////////////////
                double t = Convert.ToDouble(x);
                double g = Convert.ToDouble(y);
                double h = Convert.ToDouble(k);
                this.chart1.Series[0].Points.AddXY(myDateValue.ToString("HH:mm:ss"), t);
                this.chart2.Series[0].Points.AddXY(myDateValue.ToString("HH:mm:ss"), g);
                this.chart3.Series[0].Points.AddXY(myDateValue.ToString("HH:mm:ss"), h);
                //////////////////////////////////////////////////////////////////////////////////////////////////////                

            }
            catch (Exception)
            {

            }

        }

        private void GraphicForm_Load(object sender, EventArgs e)
        {
            try
            {
                ShowChart(1);
                DateTime myDateValue = DateTime.Now;

                ////////////////////////_GRAFİKLER_//////////////////////////////////////////////////////
                chart1.ChartAreas[0].AxisY.Minimum = 0;
                chart1.ChartAreas[0].AxisY.Maximum = 100;
                chart1.ChartAreas[0].AxisY.Interval = 10;
                chart1.ChartAreas[0].AxisX.MinorGrid.LineWidth = 0;
                chart1.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";

                chart2.ChartAreas[0].AxisY.Minimum = 0;
                chart2.ChartAreas[0].AxisY.Maximum = 10;
                chart2.ChartAreas[0].AxisY.Interval = 1;
                chart2.ChartAreas[0].AxisX.MinorGrid.LineWidth = 0;
                chart2.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";

                chart3.ChartAreas[0].AxisY.Minimum = 0;
                chart3.ChartAreas[0].AxisY.Maximum = 30;
                chart3.ChartAreas[0].AxisY.Interval = 2;
                chart3.ChartAreas[0].AxisX.MinorGrid.LineWidth = 0;
                chart3.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
                ///////////////////////////////////////////////////////////////////////////////////////

                //pictureBox2.Image = Resources.greenpng;

                //label5.Text = myDateValue.ToString("HH/mm/ss");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "hata");
            }
        }
        private int currentChart = 1; // Hangi chart'ta olduğumuzu takip eder
        private int totalCharts = 3;  // Toplam chart sayısı

        private void ShowChart(int chartIndex)
        {
            // Hepsini gizle
            chart1.Visible = false;
            chart2.Visible = false;
            chart3.Visible = false;

            // Sadece istediğimizi göster
            switch (chartIndex)
            {
                case 1: chart1.Visible = true; break;
                case 2: chart2.Visible = true; break;
                case 3: chart3.Visible = true; break;
            }

            currentChart = chartIndex;
        }

       
         // Sağ ok - ileri git
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            int next = currentChart + 1;
            if (next > totalCharts) next = 1; // Sona gelince başa dön (opsiyonel)
            ShowChart(next);
        }


        // Sol ok - geri git
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            int prev = currentChart - 1;
            if (prev < 1) prev = totalCharts; // Başa gelince sona dön (opsiyonel)
            ShowChart(prev);
        }

        
    }
}
