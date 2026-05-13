using System;
using System.Drawing;
using System.Windows.Forms;

namespace TelemetriApp
{
    public partial class AboutForm : BaseForm
    {
        public AboutForm()
        {
            InitializeComponent();
            InitAboutContent();
        }

        private void InitAboutContent()
        {
            this.BackColor = Color.FromArgb(10, 15, 30);
            this.Padding = new Padding(40);

            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.Transparent;
            mainPanel.AutoScroll = true;
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            // ── TITLE ──
            Label titleLabel = new Label();
            titleLabel.Text = "🚗  TelemetriApp";
            titleLabel.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(0, 140, 255);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(40, 30);
            mainPanel.Controls.Add(titleLabel);

            // ── SUBTITLE ──
            Label subtitleLabel = new Label();
            subtitleLabel.Text = "International Efficiency Challenge — Teknofest";
            subtitleLabel.Font = new Font("Segoe UI", 13, FontStyle.Italic);
            subtitleLabel.ForeColor = Color.FromArgb(150, 180, 220);
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(44, 80);
            mainPanel.Controls.Add(subtitleLabel);

            // ── DIVIDER ──
            Panel line = new Panel();
            line.BackColor = Color.FromArgb(0, 100, 200);
            line.Size = new Size(600, 2);
            line.Location = new Point(40, 115);
            mainPanel.Controls.Add(line);

            // ── DESCRIPTION ──
            Label descLabel = new Label();
            descLabel.Text =
                "This application was developed to monitor electric race vehicle\n" +
                "data in real time during competition.\n\n" +
                "The MCP2515 CAN Bus module on the vehicle reads speed, voltage,\n" +
                "temperature and energy data, then transmits it wirelessly via\n" +
                "LoRa E32 module to the receiver LoRa E32 module at the pit area.\n" +
                "This application visualizes the incoming data instantly.";
            descLabel.Font = new Font("Segoe UI", 11);
            descLabel.ForeColor = Color.FromArgb(200, 210, 230);
            descLabel.AutoSize = true;
            descLabel.MaximumSize = new Size(660, 0);
            descLabel.Location = new Point(40, 135);
            mainPanel.Controls.Add(descLabel);

            // ── FEATURES TITLE ──
            Label featTitle = new Label();
            featTitle.Text = "⚙️  Application Features";
            featTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            featTitle.ForeColor = Color.FromArgb(0, 140, 255);
            featTitle.AutoSize = true;
            featTitle.Location = new Point(40, 290);
            mainPanel.Controls.Add(featTitle);

            // ── FEATURES ──
            string[] features = {
                "📡  Wireless real-time data acquisition via LoRa E32 module",
                "🔌  Direct vehicle data access through MCP2515 CAN Bus integration",
                "🏎️  Real-time speed monitoring (km/h) — progress bar display",
                "⚡  Battery voltage monitoring — circular gauge display",
                "🌡️  Motor / system temperature tracking — circular gauge display",
                "🔋  Remaining energy percentage — circular gauge display",
                "💾  Automatic data logging in CSV format",
                "📊  Historical data visualization on the Graphics screen",
                "🖥️  Multi-screen interface — Home, Graphics, About, Contacts",
            };

            int yPos = 330;
            foreach (string feature in features)
            {
                Label fl = new Label();
                fl.Text = feature;
                fl.Font = new Font("Segoe UI", 10.5f);
                fl.ForeColor = Color.FromArgb(190, 205, 225);
                fl.AutoSize = true;
                fl.MaximumSize = new Size(660, 0);
                fl.Location = new Point(55, yPos);
                mainPanel.Controls.Add(fl);
                yPos += 32;
            }

            // ── TECHNICAL DETAILS ──
            Panel techBox = new Panel();
            techBox.BackColor = Color.FromArgb(20, 30, 55);
            techBox.Size = new Size(660, 110);
            techBox.Location = new Point(40, yPos + 15);
            techBox.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, techBox.ClientRectangle,
                    Color.FromArgb(0, 80, 160), ButtonBorderStyle.Solid);
            };
            mainPanel.Controls.Add(techBox);

            Label techTitle = new Label();
            techTitle.Text = "🔧  Technical Stack";
            techTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            techTitle.ForeColor = Color.FromArgb(0, 140, 255);
            techTitle.AutoSize = true;
            techTitle.Location = new Point(15, 12);
            techBox.Controls.Add(techTitle);

            Label techDetail = new Label();
            techDetail.Text =
                "Platform   :  Windows Forms (.NET)\n" +
                "Hardware  :  MCP2515 CAN Bus  +  LoRa E32 (433/868 MHz)\n" +
                "Protocol   :  CAN Bus  →  UART  →  LoRa RF  →  Serial Port\n" +
                "Logging    :  CSV (Time; Speed; Voltage; Temperature; Energy)";
            techDetail.Font = new Font("Consolas", 9.5f);
            techDetail.ForeColor = Color.FromArgb(160, 185, 215);
            techDetail.AutoSize = true;
            techDetail.Location = new Point(15, 38);
            techBox.Controls.Add(techDetail);

            // ── VERSION ──
            Label versionLabel = new Label();
            versionLabel.Text = "v1.0.0  —  Teknofest 2024";
            versionLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            versionLabel.ForeColor = Color.FromArgb(90, 110, 140);
            versionLabel.AutoSize = true;
            versionLabel.Location = new Point(40, yPos + 145);
            mainPanel.Controls.Add(versionLabel);
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {

        }
    }
}
