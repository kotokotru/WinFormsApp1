using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class WindowControllerForm : Form
    {
       
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool FlashWindow(IntPtr hWnd, bool bInvert);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

  
        private const int SW_HIDE = 0;
        private const int SW_SHOWNORMAL = 1;
        private const int SW_SHOWMINIMIZED = 2;
        private const int SW_SHOWMAXIMIZED = 3;
        private const int SW_RESTORE = 9;

        private const int GWL_STYLE = -16;
        private const int WS_THICKFRAME = 0x00040000;

     
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

     
        private TextBox txtSearch;
        private Button btnFind;
        private ListBox lstWindows;
        private GroupBox grpActions;
        private RadioButton rbHide;
        private RadioButton rbShow;
        private RadioButton rbMinimize;
        private RadioButton rbMaximize;
        private RadioButton rbRestore;
        private RadioButton rbFlash;
        private CheckBox chkToggleThickFrame;
        private Button btnExecute;
        private Button btnRefresh;

        private Dictionary<string, IntPtr> windowHandles = new Dictionary<string, IntPtr>();

        public WindowControllerForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление окнами через WinAPI";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            int yPos = 20;

            
            Label lblSearch = new Label
            {
                Text = "Заголовок окна для поиска:",
                Location = new Point(20, yPos),
                Size = new Size(200, 25)
            };
            this.Controls.Add(lblSearch);

            yPos += 30;

            txtSearch = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(300, 25)
            };
            this.Controls.Add(txtSearch);

            btnFind = new Button
            {
                Text = "Найти окно",
                Location = new Point(330, yPos),
                Size = new Size(120, 25)
            };
            btnFind.Click += BtnFind_Click;
            this.Controls.Add(btnFind);

            yPos += 35;

      
            Label lblWindows = new Label
            {
                Text = "Найденные окна:",
                Location = new Point(20, yPos),
                Size = new Size(200, 25)
            };
            this.Controls.Add(lblWindows);

            yPos += 30;

            lstWindows = new ListBox
            {
                Location = new Point(20, yPos),
                Size = new Size(430, 150)
            };
            lstWindows.SelectedIndexChanged += LstWindows_SelectedIndexChanged;
            this.Controls.Add(lstWindows);

            yPos += 160;

            btnRefresh = new Button
            {
                Text = "Обновить список",
                Location = new Point(20, yPos),
                Size = new Size(120, 30)
            };
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            yPos += 40;

          
            grpActions = new GroupBox
            {
                Text = "Выберите действие",
                Location = new Point(20, yPos),
                Size = new Size(430, 150)
            };

            int radioY = 20;
            rbHide = new RadioButton { Text = "Скрыть", Location = new Point(20, radioY), Size = new Size(100, 25) };
            radioY += 25;
            rbShow = new RadioButton { Text = "Показать", Location = new Point(20, radioY), Size = new Size(100, 25) };
            radioY += 25;
            rbMinimize = new RadioButton { Text = "Минимизировать", Location = new Point(20, radioY), Size = new Size(120, 25) };
            radioY = 20;
            rbMaximize = new RadioButton { Text = "Развернуть", Location = new Point(150, radioY), Size = new Size(100, 25) };
            radioY += 25;
            rbRestore = new RadioButton { Text = "Восстановить", Location = new Point(150, radioY), Size = new Size(100, 25) };
            radioY += 25;
            rbFlash = new RadioButton { Text = "Мигать заголовком", Location = new Point(150, radioY), Size = new Size(120, 25) };

            chkToggleThickFrame = new CheckBox
            {
                Text = "Добавить/убрать рамку изменения размера (WS_THICKFRAME)",
                Location = new Point(20, 100),
                Size = new Size(380, 30)
            };

            grpActions.Controls.AddRange(new Control[] {
                rbHide, rbShow, rbMinimize, rbMaximize, rbRestore, rbFlash, chkToggleThickFrame
            });
            this.Controls.Add(grpActions);

            yPos += 160;

            btnExecute = new Button
            {
                Text = "Выполнить действие",
                Location = new Point(20, yPos),
                Size = new Size(200, 40),
                BackColor = Color.LightGreen
            };
            btnExecute.Click += BtnExecute_Click;
            this.Controls.Add(btnExecute);

          
            rbShow.Checked = true;

         
            EnumWindows(EnumWindows, IntPtr.Zero);
        }

       
        private bool EnumWindows(IntPtr hWnd, IntPtr lParam)
        {
            int length = GetWindowTextLength(hWnd);
            if (length > 0 && IsWindowVisible(hWnd))
            {
                StringBuilder sb = new StringBuilder(length + 1);
                GetWindowText(hWnd, sb, sb.Capacity);

                string title = sb.ToString();
                string displayText = $"{title} [0x{hWnd.ToInt64():X}]";

                if (!windowHandles.ContainsKey(displayText))
                {
                    windowHandles.Add(displayText, hWnd);

                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(() => lstWindows.Items.Add(displayText)));
                    }
                    else
                    {
                        lstWindows.Items.Add(displayText);
                    }
                }
            }
            return true;
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Введите заголовок окна для поиска");
                return;
            }

            IntPtr hWnd = FindWindow(null, txtSearch.Text);
            if (hWnd != IntPtr.Zero)
            {
                string displayText = $"{txtSearch.Text} [0x{hWnd.ToInt64():X}]";

                if (!windowHandles.ContainsKey(displayText))
                {
                    windowHandles.Add(displayText, hWnd);
                    lstWindows.Items.Add(displayText);
                }

                lstWindows.SelectedItem = displayText;
                MessageBox.Show("Окно найдено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Окно не найдено", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            lstWindows.Items.Clear();
            windowHandles.Clear();
            EnumWindows(EnumWindows, IntPtr.Zero);
        }

        private void LstWindows_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstWindows.SelectedItem != null)
            {
                string key = lstWindows.SelectedItem.ToString();
                if (windowHandles.ContainsKey(key))
                {
                    IntPtr hWnd = windowHandles[key];

                    int style = GetWindowLong(hWnd, GWL_STYLE);
                    chkToggleThickFrame.Checked = (style & WS_THICKFRAME) != 0;
                }
            }
        }

        private void BtnExecute_Click(object sender, EventArgs e)
        {
            if (lstWindows.SelectedItem == null)
            {
                MessageBox.Show("Выберите окно из списка");
                return;
            }

            string key = lstWindows.SelectedItem.ToString();
            if (!windowHandles.ContainsKey(key))
            {
                MessageBox.Show("Окно не найдено в словаре");
                return;
            }

            IntPtr hWnd = windowHandles[key];

            if (rbHide.Checked)
                ShowWindow(hWnd, SW_HIDE);
            else if (rbShow.Checked)
                ShowWindow(hWnd, SW_SHOWNORMAL);
            else if (rbMinimize.Checked)
                ShowWindow(hWnd, SW_SHOWMINIMIZED);
            else if (rbMaximize.Checked)
                ShowWindow(hWnd, SW_SHOWMAXIMIZED);
            else if (rbRestore.Checked)
                ShowWindow(hWnd, SW_RESTORE);
            else if (rbFlash.Checked)
                FlashWindow(hWnd, true);

            int currentStyle = GetWindowLong(hWnd, GWL_STYLE);
            bool hasThickFrame = (currentStyle & WS_THICKFRAME) != 0;

            if (chkToggleThickFrame.Checked != hasThickFrame)
            {
                if (chkToggleThickFrame.Checked)
                {
                    currentStyle |= WS_THICKFRAME;
                }
                else
                {
            
                    currentStyle &= ~WS_THICKFRAME;
                }
                SetWindowLong(hWnd, GWL_STYLE, currentStyle);

                ShowWindow(hWnd, SW_RESTORE);
            }
        }
    }
}