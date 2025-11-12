using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace PROG7312_MunicipalServices.UI
{
    public class MainMenuForm : Form
    {
        private Button btnReportIssues;
        private Button btnEvents;
        private Button btnServiceStatus;
        private Label lblTitle;
        private Panel overlay;

        public MainMenuForm()
        {
            Text = "Municipal Services - Main Menu";
            Width = 620;
            Height = 380;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            try
            {
                this.BackgroundImage = Image.FromFile("CPT_Logo.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;

            }
            catch
            {
                this.BackColor = Color.WhiteSmoke;
            }

            overlay = new Panel()
            {
                BackColor = Color.FromArgb(140, 0, 0, 0),
                Dock = DockStyle.Fill
            };
            Controls.Add(overlay);

            lblTitle = new Label
            {
                Text = "Welcome to Municipal Services",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Height = 90,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            btnReportIssues = new Button
            {
                Text = "Report Issues",
                Width = 220,
                Height = 44,
                Top = 120,
                Left = (ClientSize.Width - 220) / 2,
                Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 144, 255), 
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReportIssues.FlatAppearance.BorderSize = 0;
            btnReportIssues.Click += (s, e) =>
            {
                using (var frm = new ReportIssueForm())
                {
                    frm.ShowDialog(this);
                }
            };

            btnEvents = new Button
            {
                Text = "Local Events & Announcements",
                Width = 280,
                Height = 44,
                Top = 180,
                Left = (ClientSize.Width - 280) / 2,
                Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEvents.FlatAppearance.BorderSize = 0;
            btnEvents.Click += BtnLocalEvents_Click;

            btnServiceStatus = new Button
            {
                Text = "Service Request Status",
                Width = 400,
                Height = 44,
                Top = 240,
                Left = (ClientSize.Width - 400) / 2,
                Font = new Font("Segoe UI Semibold", 10, FontStyle.Italic),
                BackColor = Color.FromArgb(255, 160, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
            };
            btnServiceStatus.FlatAppearance.BorderSize = 0;
            btnServiceStatus.Click += BtnServicesRequest_Click;

            overlay.Controls.Add(lblTitle);
            overlay.Controls.Add(btnReportIssues);
            overlay.Controls.Add(btnEvents);
            overlay.Controls.Add(btnServiceStatus);
        }

        private void BtnLocalEvents_Click(object sender, EventArgs e)
        {
            var eventsForm = new EventForm();
            eventsForm.ShowDialog();
        }

        private void BtnServicesRequest_Click(object sender, EventArgs e)
        {
            var sform = new ServiceRequestForm();
            sform.ShowDialog();
        }
    }
}
