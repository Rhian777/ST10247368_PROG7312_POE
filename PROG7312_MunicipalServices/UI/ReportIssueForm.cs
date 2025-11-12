using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using PROG7312_MunicipalServices.Data;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.UI
{
    public class ReportIssueForm : Form
    {
        private TextBox txtLocation;
        private ComboBox cbCategory;
        private TextBox txtOtherCategory;
        private RichTextBox rtbDescription;
        private TextBox txtAttachment;
        private Button btnBrowse;
        private PictureBox logoPicture;
        private ProgressBar prgEngagement;
        private Label lblNudge;
        private int totalSteps = 5;

        public ReportIssueForm()
        {
            Initialize();
        }

        private void Initialize()
        {
            this.Text = "Report an Issue";
            this.Size = new Size(520, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                    Color.FromArgb(240, 248, 255),
                    Color.FromArgb(224, 238, 255),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            logoPicture = new PictureBox()
            {
                Size = new Size(60, 60),
                Location = new Point(25, 20),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            if (File.Exists("CPT_Logo.png"))
                logoPicture.Image = Image.FromFile("CPT_Logo.png");

            Label lblHeader = new Label()
            {
                Text = "Report a Municipal Issue",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 51, 102),
                Location = new Point(100, 30),
                AutoSize = true
            };

            Label lblLocation = CreateLabel("Location (Ward #):", new Point(30, 100));
            txtLocation = CreateTextBox(new Point(30, 125), 400);
            txtLocation.TextChanged += (_, __) => UpdateProgress();

            Label lblCategory = CreateLabel("Category:", new Point(30, 165));
            cbCategory = new ComboBox()
            {
                Location = new Point(30, 190),
                Width = 200,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbCategory.Items.AddRange(new object[]
            {
                "Sanitation",
                "Roads",
                "Water & Utilities",
                "Electricity",
                "Parks",
                "Other"
            });
            cbCategory.SelectedIndexChanged += CbCategory_SelectedIndexChanged;
            cbCategory.SelectedIndexChanged += (_, __) => UpdateProgress();

            txtOtherCategory = CreateTextBox(new Point(250, 190), 180);
            txtOtherCategory.PlaceholderText = "Enter custom category...";
            txtOtherCategory.Visible = false;
            txtOtherCategory.TextChanged += (_, __) => UpdateProgress();

            Label lblDesc = CreateLabel("Description:", new Point(30, 230));
            rtbDescription = new RichTextBox()
            {
                Location = new Point(30, 255),
                Width = 400,
                Height = 120,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            rtbDescription.TextChanged += (_, __) => UpdateProgress();

            prgEngagement = new ProgressBar()
            {
                Location = new Point(30, 380),
                Width = 400,
                Height = 20,
                Minimum = 0,
                Maximum = totalSteps,
                Value = 0,
                ForeColor = Color.FromArgb(30, 144, 255)
            };

            lblNudge = new Label()
            {
                Location = new Point(30, 405),
                Width = 400,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(80, 80, 80),
                Text = "Let's get started—add your location."
            };

            Label lblAttachment = CreateLabel("Attach image/document (optional):", new Point(30, 435));
            txtAttachment = CreateTextBox(new Point(30, 460), 300);
            txtAttachment.ReadOnly = true;
            txtAttachment.TextChanged += (_, __) => UpdateProgress();

            btnBrowse = CreateStyledButton("Browse…", new Point(340, 460));
            btnBrowse.Click += (s, e) =>
            {
                using var dlg = new OpenFileDialog
                {
                    Title = "Select evidence (photo/doc)",
                    Filter = "Images or Docs|*.png;*.jpg;*.jpeg;*.pdf;*.doc;*.docx;*.heic|All Files|*.*"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                    txtAttachment.Text = dlg.FileName;
            };

            Button btnSubmit = CreateStyledButton("Submit Issue", new Point(170, 520));
            Button btnCancel = CreateStyledButton("Cancel", new Point(300, 520));
            btnCancel.BackColor = Color.Gray;
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.DimGray;
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.Gray;

            btnSubmit.Click += BtnSubmit_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                logoPicture, lblHeader,
                lblLocation, txtLocation,
                lblCategory, cbCategory, txtOtherCategory,
                lblDesc, rtbDescription,
                prgEngagement, lblNudge,
                lblAttachment, txtAttachment, btnBrowse,
                btnSubmit, btnCancel
            });
        }

        private void UpdateProgress()
        {
            int steps = 0;

            bool hasLocation = !string.IsNullOrWhiteSpace(txtLocation.Text);
            bool hasCategory = cbCategory.SelectedIndex >= 0;
            bool hasOtherCategory = txtOtherCategory.Visible && !string.IsNullOrWhiteSpace(txtOtherCategory.Text);
            bool hasDescription = !string.IsNullOrWhiteSpace(rtbDescription.Text);
            bool hasAttachment = !string.IsNullOrWhiteSpace(txtAttachment.Text);

            // Count steps
            if (hasLocation) steps++;
            if (hasCategory) steps++;
            if (hasOtherCategory) steps++;
            if (hasDescription) steps++;
            if (hasAttachment) steps++;

            prgEngagement.Value = Math.Min(steps, prgEngagement.Maximum);

            // Set context-sensitive nudge message
            if (!hasLocation)
                lblNudge.Text = "Let's get started—add your location.";
            else if (hasLocation && !hasCategory)
                lblNudge.Text = "Great—now pick a category.";
            else if (hasCategory && cbCategory.SelectedItem?.ToString() == "Other" && !hasOtherCategory)
                lblNudge.Text = "Please specify your custom category.";
            else if ((hasCategory && cbCategory.SelectedItem?.ToString() != "Other") || hasOtherCategory)
                lblNudge.Text = !hasDescription ? "Add a description so teams can triage." :
                                !hasAttachment ? "Optional: attach a photo or document for faster action." :
                                "You’re all set—tap Submit to send your report.";
        }

        private Label CreateLabel(string text, Point loc) => new Label()
        {
            Text = text,
            Location = loc,
            Font = new Font("Segoe UI Semibold", 10),
            ForeColor = Color.FromArgb(0, 64, 64),
            AutoSize = true
        };

        private TextBox CreateTextBox(Point loc, int width) => new TextBox()
        {
            Location = loc,
            Width = width,
            Font = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle
        };

        private Button CreateStyledButton(string text, Point location)
        {
            var btn = new Button()
            {
                Text = text,
                Location = location,
                Size = new Size(110, 35),
                Font = new Font("Segoe UI Semibold", 10),
                BackColor = Color.FromArgb(30, 144, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(0, 120, 215);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(30, 144, 255);
            return btn;
        }

        private void CbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOther = cbCategory.SelectedItem?.ToString() == "Other";
            txtOtherCategory.Visible = isOther;
            if (!isOther) txtOtherCategory.Text = "";
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text) ||
                cbCategory.SelectedIndex == -1 ||
                (cbCategory.SelectedItem?.ToString() == "Other" && string.IsNullOrWhiteSpace(txtOtherCategory.Text)) ||
                string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                MessageBox.Show("Please complete all required fields.",
                    "Incomplete Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category = cbCategory.SelectedItem?.ToString();
            if (category == "Other") category = txtOtherCategory.Text.Trim();

            var issue = new Issue
            {
                RequestID = RequestManager.Instance.GenerateNextId(),
                Location = txtLocation.Text.Trim(),
                Category = category,
                Description = rtbDescription.Text.Trim(),
                AttachmentPath = string.IsNullOrWhiteSpace(txtAttachment.Text) ? null : txtAttachment.Text.Trim(),
                Priority = DeterminePriority(category),
                Status = RequestStatus.Submitted,
                SubmittedAt = DateTime.Now
            };

            RequestManager.Instance.AddIssue(issue);

            var graph = RequestManager.Instance.LocationGraph;
            ConnectNeighborWards(graph, issue.Location);

            MessageBox.Show(
                $"Issue submitted successfully!\n\nReference ID: {issue.RequestID}\nCategory: {issue.Category}\nPriority: {issue.Priority}",
                "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ConnectNeighborWards(Graph graph, string currentWard)
        {
            int number = ExtractWardNumber(currentWard);
            var random = new Random();

            if (number > 1)
                graph.AddEdge(currentWard, $"Ward {number - 1}", random.Next(1, 10));
            if (number < 50)
                graph.AddEdge(currentWard, $"Ward {number + 1}", random.Next(1, 10));
        }

        private int ExtractWardNumber(string ward)
        {
            if (ward.StartsWith("Ward", StringComparison.OrdinalIgnoreCase))
            {
                string num = ward.Replace("Ward", "").Trim();
                if (int.TryParse(num, out int n)) return n;
            }
            return 0;
        }

        private int DeterminePriority(string category)
        {
            return category switch
            {
                "Electricity" => 1,
                "Water & Utilities" => 2,
                "Roads" => 3,
                "Sanitation" => 4,
                "Parks" => 5,
                "Other" => 6,
                _ => 7
            };
        }
    }
}
