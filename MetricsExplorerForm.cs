using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinFormsApp1
{
    public partial class MetricsExplorerForm : Form
    {
        private ListView listViewMetrics;
        private Button btnRefresh;
        private Button btnCompare;
        private System.Windows.Forms.Timer refreshTimer;

        public MetricsExplorerForm()
        {
            InitializeComponent();
            LoadMetrics();
            SubscribeToDisplaySettingsChanged();
        }

        private void InitializeComponent()
        {
            this.Text = "Исследование системных метрик";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            listViewMetrics = new ListView
            {
                Location = new Point(12, 12),
                Size = new Size(560, 380),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            listViewMetrics.Columns.Add("Параметр", 250);
            listViewMetrics.Columns.Add("Значение", 300);


            btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(12, 400),
                Size = new Size(120, 40)
            };
            btnRefresh.Click += BtnRefresh_Click;

            btnCompare = new Button
            {
                Text = "Сравнить с экраном",
                Location = new Point(140, 400),
                Size = new Size(150, 40)
            };
            btnCompare.Click += BtnCompare_Click;

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 1000;
            refreshTimer.Tick += (s, e) => LoadMetrics();

            this.Controls.AddRange(new Control[] { listViewMetrics, btnRefresh, btnCompare });
        }

        private void SubscribeToDisplaySettingsChanged()
        {
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += (s, e) =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => LoadMetrics()));
                }
                else
                {
                    LoadMetrics();
                }
            };
        }

        private void LoadMetrics()
        {
            listViewMetrics.Items.Clear();

            AddMetric("PrimaryMonitorSize", $"{SystemInformation.PrimaryMonitorSize.Width} x {SystemInformation.PrimaryMonitorSize.Height}");
            AddMetric("WorkingArea", $"{SystemInformation.WorkingArea.Width} x {SystemInformation.WorkingArea.Height} (X:{SystemInformation.WorkingArea.X}, Y:{SystemInformation.WorkingArea.Y})");
            AddMetric("BorderSize", $"{SystemInformation.BorderSize.Width} x {SystemInformation.BorderSize.Height}");
            AddMetric("CaptionHeight", $"{SystemInformation.CaptionHeight} px");
            AddMetric("ToolWindowCaptionHeight", $"{SystemInformation.ToolWindowCaptionHeight} px");
            AddMetric("MenuHeight", $"{SystemInformation.MenuHeight} px");
            AddMetric("HorizontalScrollBarHeight", $"{SystemInformation.HorizontalScrollBarHeight} px");
            AddMetric("VerticalScrollBarWidth", $"{SystemInformation.VerticalScrollBarWidth} px");
            AddMetric("MaxWindowTrackSize", $"{SystemInformation.MaxWindowTrackSize.Width} x {SystemInformation.MaxWindowTrackSize.Height}");
            AddMetric("MinimizedWindowSize", $"{SystemInformation.MinimizedWindowSize.Width} x {SystemInformation.MinimizedWindowSize.Height}");
            AddMetric("MinWindowTrackSize", $"{SystemInformation.MinWindowTrackSize.Width} x {SystemInformation.MinWindowTrackSize.Height}");
            AddMetric("MonitorCount", $"{SystemInformation.MonitorCount}");
            AddMetric("MousePresent", $"{SystemInformation.MousePresent}");
            AddMetric("Network", $"{SystemInformation.Network}");
            AddMetric("UserDomainName", $"{SystemInformation.UserDomainName}");
            AddMetric("UserName", $"{SystemInformation.UserName}");
        }

        private void AddMetric(string parameter, string value)
        {
            var item = new ListViewItem(parameter);
            item.SubItems.Add(value);
            listViewMetrics.Items.Add(item);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMetrics();
        }

        private void BtnCompare_Click(object sender, EventArgs e)
        {
            var primarySize = SystemInformation.PrimaryMonitorSize;
            var workingArea = SystemInformation.WorkingArea;

            string message = $"PrimaryMonitorSize: {primarySize.Width} x {primarySize.Height}\n" +
                            $"WorkingArea: {workingArea.Width} x {workingArea.Height}\n\n" +
                            $"Разница: {(primarySize.Height - workingArea.Height)} px по высоте\n" +
                            $"Это связано с тем, что WorkingArea исключает панель задач и другие закрепленные панели.";

            MessageBox.Show(message, "Сравнение метрик", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}