using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form mainForm = new Form
            {
                Text = "Практическая работа по Windows Forms",
                Size = new System.Drawing.Size(400, 300),
                StartPosition = FormStartPosition.CenterScreen
            };

            Button btnMetrics = new Button
            {
                Text = "1. Метрики системы",
                Location = new System.Drawing.Point(50, 50),
                Size = new System.Drawing.Size(300, 40)
            };
            btnMetrics.Click += (s, e) => new MetricsExplorerForm().Show();

            Button btnStyle = new Button
            {
                Text = "2. Управление стилями",
                Location = new System.Drawing.Point(50, 100),
                Size = new System.Drawing.Size(300, 40)
            };
            btnStyle.Click += (s, e) => new StyleManagerForm().Show();

            Button btnWinAPI = new Button
            {
                Text = "3. Управление через WinAPI",
                Location = new System.Drawing.Point(50, 150),
                Size = new System.Drawing.Size(300, 40)
            };
            btnWinAPI.Click += (s, e) => new WindowControllerForm().Show();

            Button btnCustom = new Button
            {
                Text = "4. Кастомный стиль окна",
                Location = new System.Drawing.Point(50, 200),
                Size = new System.Drawing.Size(300, 40)
            };
            btnCustom.Click += (s, e) => new CustomStyledForm().Show();

            mainForm.Controls.AddRange(new Control[] { btnMetrics, btnStyle, btnWinAPI, btnCustom });
            Application.Run(mainForm);
        }
    }
}