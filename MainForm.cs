using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;

namespace Clock
{
    public partial class MainForm : Form
    {
        // Хранилище для кастомного шрифта
        private PrivateFontCollection pfc = new PrivateFontCollection();

        public MainForm()
        {
            InitializeComponent();
            InitCustomFont();

            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Начальная настройка
            SetVisibility(false);
        }

        private void InitCustomFont()
        {
            try
            {
                // Путь к файлу шрифта (должен лежать рядом с exe)
                string fontPath = Path.Combine(Application.StartupPath, "digital_7.ttf");
                if (File.Exists(fontPath))
                {
                    pfc.AddFontFile(fontPath);
                    // Устанавливаем шрифт (размер 36, например)
                    labelTime.Font = new Font(pfc.Families[0], 36, FontStyle.Regular);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки шрифта: " + ex.Message);
            }
        }

        void SetVisibility(bool visible)
        {
            cbShowDate.Visible = visible;
            cbShowWeekday.Visible = visible;
            btnHideControls.Visible = visible;

            this.ShowInTaskbar = visible;
            this.FormBorderStyle = visible ? FormBorderStyle.FixedSingle : FormBorderStyle.None;

            // Если скрываем элементы, делаем фон прозрачным (TransparencyKey)
            this.TransparencyKey = visible ? Color.Empty : this.BackColor;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string timeText = now.ToString("HH:mm:ss");

            if (cbShowDate.Checked)
                timeText += $"\n{now.ToString("yyyy.MM.dd")}";

            if (cbShowWeekday.Checked)
                timeText += $"\n{now.DayOfWeek}";

            labelTime.Text = timeText;
            notifyIcon.Text = timeText.Length > 63 ? timeText.Substring(0, 60) + "..." : timeText;
        }

        // --- Работа с цветом ---

        private void tsmiTextColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = labelTime.ForeColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    labelTime.ForeColor = cd.Color;
                }
            }
        }

        private void tsmiBackColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = this.BackColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    this.BackColor = cd.Color;
                    // Если мы в режиме без рамок, нужно обновить TransparencyKey
                    if (this.FormBorderStyle == FormBorderStyle.None)
                    {
                        this.TransparencyKey = cd.Color;
                    }
                }
            }
        }

        // --- Управление интерфейсом ---

        private void btnHideControls_Click(object sender, EventArgs e)
        {
            tsmiShowControls.Checked = false; // Это вызовет CheckedChanged
        }

        private void tsmiShowControls_CheckedChanged(object sender, EventArgs e)
        {
            SetVisibility(tsmiShowControls.Checked);
        }

        private void tsmiTopmost_Click(object sender, EventArgs e) => this.TopMost = tsmiTopmost.Checked;

        // Синхронизация CheckBox и MenuItems
        private void tsmiShowDate_CheckedChanged(object sender, EventArgs e) => cbShowDate.Checked = tsmiShowDate.Checked;
        private void cbShowDate_CheckedChanged(object sender, EventArgs e) => tsmiShowDate.Checked = cbShowDate.Checked;

        private void tsmiShowWeekday_CheckedChanged(object sender, EventArgs e) => cbShowWeekday.Checked = tsmiShowWeekday.Checked;
        private void cbShowWeekday_CheckedChanged(object sender, EventArgs e) => tsmiShowWeekday.Checked = cbShowWeekday.Checked;

        private void tsmiQuit_Click(object sender, EventArgs e) => Application.Exit();

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }
    }
}