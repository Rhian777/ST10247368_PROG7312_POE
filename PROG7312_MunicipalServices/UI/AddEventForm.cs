using PROG7312_MunicipalServices.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace PROG7312_MunicipalServices.UI
{
    public class AddEventForm : Form
    {
        public EventItem Result { get; private set; }

        private TextBox txtTitle;
        private ComboBox cbCategory;
        private TextBox txtOtherCategory;
        private TextBox txtLocation;
        private DateTimePicker dtDate;
        private NumericUpDown nudPriority;
        private TextBox txtDescription;
        private PictureBox logoPicture;

        public AddEventForm()
        {
            Initialize();
        }

        private void Initialize()
        {
            this.Text = "Add New Event";
            this.Size = new Size(500, 620);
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

            logoPicture.Image = Image.FromFile("CPT_Logo.png");

            Label lblHeader = new Label()
            {
                Text = "Create a New Event",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 51, 102),
                Location = new Point(100, 30),
                AutoSize = true
            };

            Label lblTitle = CreateLabel("Title:", new Point(30, 100));
            txtTitle = CreateTextBox(new Point(30, 125), 400);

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
                "Community",
                "Culture",
                "Roads",
                "Utilities",
                "Safety",
                "Education",
                "Health",
                "Other"
            });
            cbCategory.SelectedIndexChanged += CbCategory_SelectedIndexChanged;

            txtOtherCategory = CreateTextBox(new Point(250, 190), 180);
            txtOtherCategory.PlaceholderText = "Enter custom category...";
            txtOtherCategory.Visible = false;

            Label lblLocation = CreateLabel("Location:", new Point(30, 230));
            txtLocation = CreateTextBox(new Point(30, 255), 400);

            Label lblDate = CreateLabel("Date:", new Point(30, 295));
            dtDate = new DateTimePicker()
            {
                Location = new Point(30, 320),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                MinDate = DateTime.Today
            };

            Label lblPriority = CreateLabel("Priority (1 = highest):", new Point(250, 295));
            nudPriority = new NumericUpDown()
            {
                Location = new Point(250, 320),
                Minimum = 1,
                Maximum = 10,
                Value = 5,
                Font = new Font("Segoe UI", 10)
            };

            Label lblDesc = CreateLabel("Description:", new Point(30, 360));
            txtDescription = new TextBox()
            {
                Location = new Point(30, 385),
                Width = 400,
                Height = 100,
                Multiline = true,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnAdd = CreateStyledButton("Add Event", new Point(170, 520));
            Button btnCancel = CreateStyledButton("Cancel", new Point(300, 520));
            btnCancel.BackColor = Color.Gray;
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.DimGray;
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.Gray;

            btnAdd.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.Add(logoPicture);
            this.Controls.Add(lblHeader);
            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle,
                lblCategory, cbCategory, txtOtherCategory,
                lblLocation, txtLocation,
                lblDate, dtDate,
                lblPriority, nudPriority,
                lblDesc, txtDescription,
                btnAdd, btnCancel
            });
        }

        private Label CreateLabel(string text, Point loc)
        {
            return new Label()
            {
                Text = text,
                Location = loc,
                Font = new Font("Segoe UI Semibold", 10),
                ForeColor = Color.FromArgb(0, 64, 64),
                AutoSize = true
            };
        }

        private TextBox CreateTextBox(Point loc, int width)
        {
            return new TextBox()
            {
                Location = loc,
                Width = width,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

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
            bool isOther = cbCategory.SelectedItem != null && cbCategory.SelectedItem.ToString() == "Other";
            txtOtherCategory.Visible = isOther;
            if (!isOther)
                txtOtherCategory.Text = "";
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                cbCategory.SelectedIndex == -1 ||
                (cbCategory.SelectedItem.ToString() == "Other" && string.IsNullOrWhiteSpace(txtOtherCategory.Text)) ||
                string.IsNullOrWhiteSpace(txtLocation.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please complete all fields before adding the event.",
                    "Incomplete Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("You cannot create an event for a past date.",
                    "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category = cbCategory.SelectedItem.ToString();
            if (category == "Other")
                category = txtOtherCategory.Text.Trim();

            Result = new EventItem
            {
                Title = txtTitle.Text.Trim(),
                Category = category,
                Description = txtDescription.Text.Trim(),
                Date = dtDate.Value.Date,
                Location = txtLocation.Text.Trim(),
                Priority = (int)nudPriority.Value
            };

            this.DialogResult = DialogResult.OK;
        }
    }
}
