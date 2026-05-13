using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ActivationContext;

namespace TelemetriApp
{
    public partial class BaseForm : Form
    {
      
        public BaseForm()
        {
            InitializeComponent();
          
        }

        private void BaseForm_Load(object sender, EventArgs e)
        {
           // butonları bağla
            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Click -= NavigationButton_Click; // önce kaldır
                    btn.Click += NavigationButton_Click; // sonra ekle (çift bağlanmasın)
                }
            }
        }

        private void NavigationButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            Form nextForm = null;

            switch (btn.Text)
            {
                case "Home":
                    nextForm = new MainForm();
                    break;
                case "Graphics":
                    nextForm = new GraphicForm();
                    break;
                case "About":
                    nextForm = new AboutForm();
                    break;
                case "Contacts":
                    nextForm = new ContactForm();
                    break;
            }

            if (nextForm != null)
            {
                // mevcut formun konumunu ve boyutunu aktar
                nextForm.StartPosition = FormStartPosition.Manual;
                nextForm.Location = this.Location;
                nextForm.Size = this.Size;
                nextForm.WindowState = this.WindowState;
                nextForm.Show();
                this.Hide();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
