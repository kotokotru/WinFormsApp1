using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class CustomStyledForm : Form
    {
        private const int WM_NCHITTEST = 0x84;
        private const int HTCLIENT = 0x1;
        private const int HTCAPTION = 0x2;
        private const int HTLEFT = 0xA;
        private const int HTRIGHT = 0xB;
        private const int HTTOP = 0xC;
        private const int HTTOPLEFT = 0xD;
        private const int HTTOPRIGHT = 0xE;
        private const int HTBOTTOM = 0xF;
        private const int HTBOTTOMLEFT = 0x10;
        private const int HTBOTTOMRIGHT = 0x11;

        private const int CS_DROPSHADOW = 0x00020000;
        private const int WM_NCPAINT = 0x0085;

        private Panel titleBar;
        private Label titleLabel;
        private Button btnMinimize;
        private Button btnMaximize;
        private Button btnClose;
        private bool isDragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        public CustomStyledForm()
        {
            InitializeCustomStyle();
        }

        private void InitializeCustomStyle()
        {
            this.Text = "Современное окно";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(240, 240, 240);

            titleBar = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(45, 45, 48)
            };

            titleBar.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    titleBar.ClientRectangle,
                    Color.FromArgb(60, 60, 65),
                    Color.FromArgb(30, 30, 35),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(brush, titleBar.ClientRectangle);
                }
            };

            titleLabel = new Label
            {
                Text = this.Text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Location = new Point(15, 10),
                AutoSize = true
            };

            btnClose = CreateTitleBarButton("×", new Point(this.Width - 45, 5));
            btnClose.Click += (s, e) => this.Close();
            btnClose.MouseEnter += (s, e) => btnClose.BackColor = Color.FromArgb(232, 17, 35);
            btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.FromArgb(45, 45, 48);

            btnMaximize = CreateTitleBarButton("□", new Point(this.Width - 85, 5));
            btnMaximize.Click += BtnMaximize_Click;
            btnMaximize.MouseEnter += (s, e) => btnMaximize.BackColor = Color.FromArgb(60, 60, 65);
            btnMaximize.MouseLeave += (s, e) => btnMaximize.BackColor = Color.FromArgb(45, 45, 48);

            btnMinimize = CreateTitleBarButton("─", new Point(this.Width - 125, 5));
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMinimize.MouseEnter += (s, e) => btnMinimize.BackColor = Color.FromArgb(60, 60, 65);
            btnMinimize.MouseLeave += (s, e) => btnMinimize.BackColor = Color.FromArgb(45, 45, 48);

            titleBar.Controls.AddRange(new Control[] { titleLabel, btnMinimize, btnMaximize, btnClose });
            this.Controls.Add(titleBar);

            AddSampleContent();

            titleBar.MouseDown += TitleBar_MouseDown;
            titleBar.MouseMove += TitleBar_MouseMove;
            titleBar.MouseUp += TitleBar_MouseUp;
            titleBar.MouseDoubleClick += TitleBar_MouseDoubleClick;
            this.Resize += CustomStyledForm_Resize;
        }

        private Button CreateTitleBarButton(string text, Point location)
        {
            return new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(30, 30),
                Location = location,
                Cursor = Cursors.Hand
            };
        }

        private void AddSampleContent()
        {
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White
            };

            Label lblTitle = new Label
            {
                Text = "Современное окно с кастомным заголовком",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.FromArgb(45, 45, 48)
            };

            Label lblDescription = new Label
            {
                Text = "Особенности:\n" +
                      "✓ Кастомный заголовок с градиентом\n" +
                      "✓ Перетаскивание окна за заголовок\n" +
                      "✓ Двойной клик для разворачивания\n" +
                      "✓ Изменение размера за края\n" +
                      "✓ Современный дизайн",
                Location = new Point(20, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            contentPanel.Controls.AddRange(new Control[] { lblTitle, lblDescription });
            this.Controls.Add(contentPanel);
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragCursorPoint = Cursor.Position;
                dragFormPoint = this.Location;
            }
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point diff = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(diff));
            }
        }

        private void TitleBar_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void TitleBar_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaximize.Text = "❐";
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximize.Text = "□"; 
            }
        }

        private void CustomStyledForm_Resize(object sender, EventArgs e)
        {
            btnClose.Location = new Point(this.Width - 45, 5);
            btnMaximize.Location = new Point(this.Width - 85, 5);
            btnMinimize.Location = new Point(this.Width - 125, 5);
            titleBar.Width = this.Width;
        }

        protected override void WndProc(ref Message m)
        {
            const int RESIZE_HANDLE_SIZE = 10;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);

                if (this.WindowState == FormWindowState.Normal)
                {
                    Point cursor = this.PointToClient(Cursor.Position);

                    if (cursor.X <= RESIZE_HANDLE_SIZE && cursor.Y <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTTOPLEFT;
                    else if (cursor.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE && cursor.Y <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTTOPRIGHT;
                    else if (cursor.X <= RESIZE_HANDLE_SIZE && cursor.Y >= this.ClientSize.Height - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (cursor.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE && cursor.Y >= this.ClientSize.Height - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else if (cursor.X <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTLEFT;
                    else if (cursor.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTRIGHT;
                    else if (cursor.Y <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTTOP;
                    else if (cursor.Y >= this.ClientSize.Height - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTBOTTOM;
                }
                return;
            }

            base.WndProc(ref m);
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }
    }
}