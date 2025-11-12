using System;
using System.Linq;
using System.Windows.Forms;
using PROG7312_MunicipalServices.Data;
using PROG7312_MunicipalServices.Models;

namespace PROG7312_MunicipalServices.UI
{
    public partial class ServiceRequestForm : Form
    {
        private ListView lv;
        private Button btnSearch;
        private Button btnFindTopIssue;
        private Button btnListWards;
        private Button btnBFS;
        private Button btnBack;
        private Button btnMST;
        private TextBox txtSearch;
        private TextBox txtLog;

        public ServiceRequestForm()
        {
            Initialize();
            LoadIssuesToList();
        }

        private void Initialize()
        {
            this.Text = "Service Request Status";
            this.Width = 940;
            this.Height = 640;

            lv = new ListView
            {
                Left = 10,
                Top = 10,
                Width = 540,
                Height = 480,
                View = View.Details,
                FullRowSelect = true
            };
            lv.Columns.Add("ID", 60);
            lv.Columns.Add("Category", 120);
            lv.Columns.Add("Location", 140);
            lv.Columns.Add("Status", 100);
            lv.Columns.Add("Priority", 60);

            Label lsearch = new Label { Left = 560, Top = 10, Text = "Search Issues by ID:" };

            txtSearch = new TextBox { Left = 560, Top = 30, Width = 160 };
            btnSearch = new Button { Left = 740, Top = 30, Width = 120, Text = "Search by ID" };
            btnSearch.Click += BtnSearch_Click;


            btnFindTopIssue = new Button { Left = 560, Top = 110, Width = 140, Text = "Show Top Priority" };
            btnFindTopIssue.Click += BtnTopPriority_Click;

            btnListWards = new Button { Left = 560, Top = 150, Width = 140, Text = "Show Issues by Ward" };
            btnListWards.Click += BtnByWard_Click;

            btnBFS = new Button { Left = 560, Top = 190, Width = 140, Text = "Traverse Wards (BFS)" };
            btnBFS.Click += BtnBFS_Click;

            btnMST = new Button { Left = 560, Top = 230, Width = 140, Text = "Ward Distribution (MST)" };
            btnMST.Click += BtnMST_Click;

            txtLog = new TextBox
            {
                Left = 560,
                Top = 270,
                Width = 340,
                Height = 260,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            btnBack = new Button { Left = 560, Top = 550, Width = 140, Text = "Back to Menu" };
            btnBack.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lv, lsearch, txtSearch, btnSearch,
                btnFindTopIssue, btnListWards,
                btnBFS, btnMST, txtLog, btnBack
            });
        }

        private void LoadIssuesToList()
        {
            lv.Items.Clear();

            var allIssues = RequestManager.Instance.GetAllIssues()
                .GroupBy(i => i.Location)
                .OrderBy(g => g.Key);

            var groupList = allIssues.ToList();

            for (int g = 0; g < groupList.Count; g++)
            {
                var group = groupList[g];
                var header = new ListViewItem($"--- {group.Key.ToUpper()} ---");
                header.BackColor = System.Drawing.Color.LightSteelBlue;
                lv.Items.Add(header);

                var sortedIssues = group.OrderBy(i => i.Priority).ToList();

                for (int i = 0; i < sortedIssues.Count; i++)
                {
                    var issue = sortedIssues[i];
                    var item = new ListViewItem(issue.RequestID.ToString());
                    item.SubItems.Add(issue.Category);
                    item.SubItems.Add(issue.Location);
                    item.SubItems.Add(issue.Status.ToString());
                    item.SubItems.Add(issue.Priority.ToString());
                    lv.Items.Add(item);
                }
            }

        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearch.Text.Trim(), out int id))
            {
                MessageBox.Show("Enter a numeric Request ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var issue = RequestManager.Instance.FindIssueById(id);

            if (issue == null)
            {
                MessageBox.Show("Request not found.");
                return;
            }

            txtLog.Clear();

            txtLog.AppendText(
                $"Found: #{issue.RequestID} [{issue.Category}] {issue.Location}\r\n" +
                $"Status: {issue.Status}\r\n" +
                $"Priority: {issue.Priority}\r\n" +
                $"Description: {issue.Description}\r\n" +
                $"Submitted: {issue.SubmittedAt}\r\n\r\n");
        }

        private void BtnTopPriority_Click(object sender, EventArgs e)
        {
            var issue = RequestManager.Instance.GetTopPriorityIssue();

            if (issue == null)
            {
                txtLog.AppendText("No issues available.\r\n");
                return;
            }

            txtLog.Clear();

            txtLog.AppendText(
                $"Top Priority Issue:\r\n" +
                $"ID: {issue.RequestID}, {issue.Category}, {issue.Location}\r\n" +
                $"Priority: {issue.Priority}, Status: {issue.Status}\r\n" +
                $"Description: {issue.Description}\r\n\r\n");
        }

        private void BtnByWard_Click(object sender, EventArgs e)
        {
            txtLog.Clear();

            var wards = RequestManager.Instance.GetAllWards();

            if (!wards.Any())
            {
                txtLog.AppendText("No wards found.\r\n");
                return;
            }

            var sortedWards = wards.OrderBy(w => w).ToList();

            for (int i = 0; i < sortedWards.Count; i++)
            {
                string ward = sortedWards[i];
                txtLog.AppendText($"=== {ward} ===\r\n");

                var issues = RequestManager.Instance.GetIssuesByWard(ward).OrderBy(i => i.Priority).ToList();

                for (int j = 0; j < issues.Count; j++)
                {
                    var issue = issues[j];
                    txtLog.AppendText($"• #{issue.RequestID} [{issue.Category}] - Priority {issue.Priority}\r\n");
                }

                txtLog.AppendText("\r\n");
            }

        }

        private void BtnBFS_Click(object sender, EventArgs e)
        {
            var graph = RequestManager.Instance.LocationGraph;

            var wards = RequestManager.Instance.GetAllWards();

            if (!wards.Any())
            {
                txtLog.AppendText("No wards available for traversal.\r\n");
                return;
            }

            string start = wards.First();

            txtLog.Clear();

            txtLog.AppendText($"BFS Traversal starting from {start}:\r\n");

            var wardResults = graph.BFS(start).ToList();

            for (int i = 0; i < wardResults.Count; i++)
            {
                string ward = wardResults[i];
                txtLog.AppendText($" - {ward}\r\n");
            }

            txtLog.AppendText("\r\n");
        }

        private void BtnMST_Click(object sender, EventArgs e)
        {
            var mst = RequestManager.Instance.GetWardMST();

            txtLog.Clear();

            if (mst.Count == 0)
            {
                txtLog.AppendText("No MST available. Make sure wards are connected.\r\n");
                return;
            }

            txtLog.AppendText("Minimum Spanning Tree Edges:\r\n");

            for (int i = 0; i < mst.Count; i++)
            {
                var edge = mst[i];
                var from = edge.Item1;
                var to = edge.Item2;
                var weight = edge.Item3;

                txtLog.AppendText($"{from} --({weight})--> {to}\r\n");
            }

        }

    }
}


