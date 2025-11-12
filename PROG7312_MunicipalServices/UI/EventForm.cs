using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.UI
{
    internal class EventForm : Form
    {
        private readonly EventManager _manager = new EventManager();
        private readonly RecommendationEngine _rec = new RecommendationEngine();

        private ListView lvEvents;
        private TextBox txtSearch;
        private ComboBox cbCategory;
        private DateTimePicker dtFrom;
        private Button btnSearch;
        private Button btnAdd;
        private ListBox lbRecommendations;
        private Label lblProgress;

        private PictureBox logoPicture;

        public EventForm()
        {
            InitializeComponents();
            LoadCategories();
            PopulateList(_manager.GetAllEvents());
            ShowNudge("Welcome! Search events or browse recommendations.");
        }

        private void InitializeComponents()
        {
            this.Text = "Local Events & Announcements";
            this.Size = new Size(950, 650);
            this.Padding = new Padding(0, 0, 0, 20);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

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
                Size = new Size(70, 70),
                Location = new Point(20, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
            };

            logoPicture.Image = Image.FromFile("CPT_Logo.png");

            Label lblTitle = new Label()
            {
                Text = "Local Events & Announcements",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 25),
                ForeColor = Color.FromArgb(0, 51, 102)
            };

            txtSearch = new TextBox()
            {
                PlaceholderText = "Search by title, description, or location...",
                Location = new Point(30, 100),
                Size = new Size(320, 28),
                Font = new Font("Segoe UI", 10)
            };

            cbCategory = new ComboBox()
            {
                Location = new Point(360, 100),
                Size = new Size(150, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            dtFrom = new DateTimePicker()
            {
                Location = new Point(520, 100),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                Width = 120
            };

            btnSearch = CreateStyledButton("Search", new Point(660, 100));
            btnSearch.Click += BtnSearch_Click;

            lvEvents = new ListView()
            {
                Location = new Point(30, 150),
                Size = new Size(580, 400),
                View = View.Details,
                FullRowSelect = true,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            lvEvents.Columns.Add("Date", 90);
            lvEvents.Columns.Add("Title", 220);
            lvEvents.Columns.Add("Category", 100);
            lvEvents.Columns.Add("Location", 120);
            lvEvents.DoubleClick += LvEvents_DoubleClick;

            Label lblRec = new Label()
            {
                Text = "Recommended for You",
                Location = new Point(640, 150),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 11),
                ForeColor = Color.FromArgb(0, 64, 64)
            };

            lbRecommendations = new ListBox()
            {
                Location = new Point(640, 180),
                Size = new Size(270, 220),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            lbRecommendations.DoubleClick += LbRecommendations_DoubleClick;

            btnAdd = CreateStyledButton("Add Event", new Point(640, 420));
            btnAdd.Click += BtnAdd_Click;

            Button btnBack = CreateStyledButton("Back to Menu", new Point(30, this.ClientSize.Height - 70));
            btnBack.BackColor = Color.FromArgb(128, 128, 128);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.Click += (s, e) => this.Close();


            lblProgress = new Label()
            {
                Location = new Point(640, 470),
                Size = new Size(270, 80),
                AutoSize = false,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.DarkSlateGray
            };

            this.Controls.Add(logoPicture);
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtSearch);
            this.Controls.Add(cbCategory);
            this.Controls.Add(dtFrom);
            this.Controls.Add(btnSearch);
            this.Controls.Add(lvEvents);
            this.Controls.Add(lblRec);
            this.Controls.Add(lbRecommendations);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnBack);
            this.Controls.Add(lblProgress);
        }

        private Button CreateStyledButton(string text, Point location)
        {
            var btn = new Button()
            {
                Text = text,
                Location = location,
                Size = new Size(140, 35),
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

        private void LoadCategories()
        {
            cbCategory.Items.Clear();
            cbCategory.Items.Add("All");
            foreach (var c in _manager.GetCategories())
                cbCategory.Items.Add(c);
            cbCategory.SelectedIndex = 0;
        }

        private void PopulateList(IEnumerable<EventItem> events)
        {
            lvEvents.Items.Clear();
            foreach (var e in events)
            {
                var it = new ListViewItem(e.Date.ToString("yyyy-MM-dd"));
                it.SubItems.Add(e.Title);
                it.SubItems.Add(e.Category);
                it.SubItems.Add(e.Location);
                it.Tag = e;

                if (e.Date < DateTime.Today)
                {
                    it.ForeColor = Color.Gray;
                    it.Font = new Font(it.Font, FontStyle.Italic);
                }

                lvEvents.Items.Add(it);
            }

            UpdateRecommendations();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text;
            DateTime? from = dtFrom.Value.Date;
            string category = (cbCategory.SelectedItem != null && cbCategory.SelectedItem.ToString() != "All")
                ? cbCategory.SelectedItem.ToString() : null;

            _rec.RecordSearch(query, category);

            var results = _manager.Search(query, from, category);
            PopulateList(results);
            ShowNudge($"Search complete: {results.Count()} result(s).");
        }

        private void UpdateRecommendations()
        {
            lbRecommendations.Items.Clear();
            var recs = _rec.Recommend(_manager, 5);
            foreach (var r in recs)
                lbRecommendations.Items.Add(r);

            if (lbRecommendations.Items.Count == 0)
                lbRecommendations.Items.Add("No recommendations yet. Try searching!");
        }

        private void LvEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lvEvents.SelectedItems.Count == 0) return;
            var ev = lvEvents.SelectedItems[0].Tag as EventItem;
            if (ev == null) return;

            MessageBox.Show($"{ev.Title}\n\nCategory: {ev.Category}\nDate: {ev.Date:yyyy-MM-dd}\nLocation: {ev.Location}\n\n{ev.Description}",
                "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LbRecommendations_DoubleClick(object sender, EventArgs e)
        {
            if (lbRecommendations.SelectedItem == null) return;
            if (lbRecommendations.SelectedItem is EventItem ev)
            {
                MessageBox.Show($"{ev.Title}\n\nCategory: {ev.Category}\nDate: {ev.Date:yyyy-MM-dd}\nLocation: {ev.Location}\n\n{ev.Description}",
                    "Recommended Event", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddEventForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _manager.AddEvent(dlg.Result);
                    LoadCategories();
                    PopulateList(_manager.GetAllEvents());
                    ShowNudge("Event added — thank you!");
                }
            }
        }

        private async void ShowNudge(string message)
        {
            lblProgress.Text = message;
            await Task.Delay(6000);
            if (!this.IsDisposed)
                lblProgress.Text = "";
        }
    }
}


