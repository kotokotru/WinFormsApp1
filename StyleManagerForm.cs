using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class StyleManagerForm : Form
    {
        private CheckBox chkTopMost;
        private CheckBox chkShowInTaskbar;
        private CheckBox chkMinimizeBox;
        private CheckBox chkMaximizeBox;
        private ComboBox cmbBorderStyle;
        private ComboBox cmbWindowState;
        private Button btnApply;
        private Button btnCreateToolWindow;
        private Button btnClose;

        public StyleManagerForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление стилями окна";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            int yPos = 20;

            chkTopMost = new CheckBox
            {
                Text = "TopMost (Поверх всех окон)",
                Location = new Point(20, yPos),
                Size = new Size(300, 30)
            };
            chkTopMost.CheckedChanged += StyleChanged;

            yPos += 35;

            chkShowInTaskbar = new CheckBox
            {
                Text = "ShowInTaskbar (Отображать в панели задач)",
                Location = new Point(20, yPos),
                Size = new Size(300, 30)
            };
            chkShowInTaskbar.CheckedChanged += StyleChanged;

            yPos += 35;

            chkMinimizeBox = new CheckBox
            {
                Text = "MinimizeBox (Кнопка Свернуть)",
                Location = new Point(20, yPos),
                Size = new Size(300, 30),
                Checked = this.MinimizeBox
            };
            chkMinimizeBox.CheckedChanged += StyleChanged;

            yPos += 35;

            chkMaximizeBox = new CheckBox
            {
                Text = "MaximizeBox (Кнопка Развернуть)",
                Location = new Point(20, yPos),
                Size = new Size(300, 30),
                Checked = this.MaximizeBox
            };
            chkMaximizeBox.CheckedChanged += StyleChanged;

            yPos += 35;

            Label lblBorderStyle = new Label
            {
                Text = "FormBorderStyle:",
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            cmbBorderStyle = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBorderStyle.Items.AddRange(Enum.GetNames(typeof(FormBorderStyle)));
            cmbBorderStyle.SelectedIndex = 4; 
            cmbBorderStyle.SelectedIndexChanged += StyleChanged;

            yPos += 35;


            Label lblWindowState = new Label
            {
                Text = "WindowState:",
                Location = new Point(20, yPos),
                Size = new Size(120, 25)
            };

            cmbWindowState = new ComboBox
            {
                Location = new Point(150, yPos),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbWindowState.Items.AddRange(Enum.GetNames(typeof(FormWindowState)));
            cmbWindowState.SelectedIndex = 0; 

            yPos += 45;

            btnApply = new Button
            {
                Text = "Применить стили",
                Location = new Point(20, yPos),
                Size = new Size(150, 35)
            };
            btnApply.Click += BtnApply_Click;

            btnCreateToolWindow = new Button
            {
                Text = "Создать ToolWindow",
                Location = new Point(180, yPos),
                Size = new Size(150, 35)
            };
            btnCreateToolWindow.Click += BtnCreateToolWindow_Click;

            yPos += 45;

            btnClose = new Button
            {
                Text = "Закрыть (для FormBorderStyle=None)",
                Location = new Point(20, yPos),
                Size = new Size(310, 35),
                BackColor = Color.LightCoral
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                chkTopMost, chkShowInTaskbar, chkMinimizeBox, chkMaximizeBox,
                lblBorderStyle, cmbBorderStyle, lblWindowState, cmbWindowState,
                btnApply, btnCreateToolWindow, btnClose
            });
        }

        private void StyleChanged(object sender, EventArgs e)
        {
            this.TopMost = chkTopMost.Checked;
            this.ShowInTaskbar = chkShowInTaskbar.Checked;
            this.MinimizeBox = chkMinimizeBox.Checked;
            this.MaximizeBox = chkMaximizeBox.Checked;

            if (cmbBorderStyle.SelectedItem != null)
            {
                this.FormBorderStyle = (FormBorderStyle)Enum.Parse(typeof(FormBorderStyle),
                    cmbBorderStyle.SelectedItem.ToString());
            }

            if (this.FormBorderStyle == FormBorderStyle.None)
            {
                btnClose.Visible = true;
                MessageBox.Show("Заголовок и рамка исчезли. Используйте кнопку 'Закрыть' для выхода.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btnClose.Visible = false;
            }
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (cmbWindowState.SelectedItem != null)
            {
                this.WindowState = (FormWindowState)Enum.Parse(typeof(FormWindowState),
                    cmbWindowState.SelectedItem.ToString());
            }
        }

        private void BtnCreateToolWindow_Click(object sender, EventArgs e)
        {
            Form toolWindow = new Form
            {
                Text = "Tool Window",
                Size = new Size(300, 200),
                FormBorderStyle = FormBorderStyle.FixedToolWindow,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent
            };

            Label lblInfo = new Label
            {
                Text = "Это инструментальное окно\nFormBorderStyle.FixedToolWindow\nShowInTaskbar = false",
                Location = new Point(50, 50),
                Size = new Size(200, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            toolWindow.Controls.Add(lblInfo);

            toolWindow.Show();
        }
    }
}