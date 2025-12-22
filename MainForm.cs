using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clock
{
    public partial class MainForm : Form
    {
        private ContextMenuStrip contextMenu;

        public MainForm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Создаем контекстное меню
            CreateContextMenu();

            // Привязываем контекстное меню к элементам
            labelTime.ContextMenuStrip = contextMenu;
            notifyIcon.ContextMenuStrip = contextMenu;

            // Запускаем таймер
            timer.Start();

            // Устанавливаем позицию в правом верхнем углу при загрузке формы
            this.Load += MainForm_Load;

            // Обновляем позицию при изменении размера формы
            this.Resize += (s, e) => PositionClockTopRight();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            PositionClockTopRight();
        }

        private void PositionClockTopRight()
        {
            // Получаем размеры экрана
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;

            // Устанавливаем позицию формы в правом верхнем углу
            this.Location = new Point(
                screen.Width - this.Width,
                0
            );

            // Чтобы форма всегда была поверх других окон
            this.TopMost = true;
        }

        private void CreateContextMenu()
        {
            contextMenu = new ContextMenuStrip();

            // Добавляем элементы в меню
            var showDateItem = new ToolStripMenuItem("Показывать дату");
            showDateItem.Checked = cbShowDate.Checked;
            showDateItem.CheckOnClick = true;
            showDateItem.Click += (s, e) =>
            {
                cbShowDate.Checked = showDateItem.Checked;
            };

            var showWeekdayItem = new ToolStripMenuItem("Показывать день недели");
            showWeekdayItem.Checked = cbShowWeekday.Checked;
            showWeekdayItem.CheckOnClick = true;
            showWeekdayItem.Click += (s, e) =>
            {
                cbShowWeekday.Checked = showWeekdayItem.Checked;
            };

            var showControlsItem = new ToolStripMenuItem("Показать элементы управления");
            showControlsItem.Click += (s, e) =>
            {
                SetVisibility(true);
            };

            var hideControlsItem = new ToolStripMenuItem("Скрыть элементы управления");
            hideControlsItem.Click += (s, e) =>
            {
                SetVisibility(false);
            };

            var exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) =>
            {
                Application.Exit();
            };

            // Добавляем элементы в меню
            contextMenu.Items.Add(showDateItem);
            contextMenu.Items.Add(showWeekdayItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(showControlsItem);
            contextMenu.Items.Add(hideControlsItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(exitItem);
        }

        void SetVisibility(bool visible)
        {
            cbShowDate.Visible = visible;
            cbShowWeekday.Visible = visible;
            btnHideControls.Visible = visible;
            this.ShowInTaskbar = visible;
            this.FormBorderStyle = visible ? FormBorderStyle.FixedSingle : FormBorderStyle.None;
            this.TransparencyKey = visible ? Color.Empty : this.BackColor;

            // Обновляем позицию после изменения видимости
            if (visible)
            {
                PositionClockTopRight();
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            // Проверяем, создан ли labelTime (на всякий случай)
            if (labelTime != null)
            {
                labelTime.Text = DateTime.Now.ToString
                    (
                    "hh:mm:ss tt",
                    System.Globalization.CultureInfo.InvariantCulture
                    );

                if (cbShowDate.Checked)
                    labelTime.Text += $"\n{DateTime.Now.ToString("yyyy.MM.dd")}";

                if (cbShowWeekday.Checked)
                    labelTime.Text += $"\n{DateTime.Now.DayOfWeek}";

                notifyIcon.Text = labelTime.Text;
            }
        }

        private void btnHideControls_Click(object sender, EventArgs e)
        {
            SetVisibility(false);
        }

        private void labelTime_MouseHover(object sender, EventArgs e)
        {
            SetVisibility(true);
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.TopMost = false;
        }

        // Обработчик для отображения контекстного меню при ПКМ на форме
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Right)
            {
                contextMenu.Show(this, e.Location);
            }
        }

        // Обработчик для показа формы при двойном клике на иконке в трее
        private void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.WindowState = FormWindowState.Normal;
                this.Show();
                PositionClockTopRight();
            }
        }
    }
}