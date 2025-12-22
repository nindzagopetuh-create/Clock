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

            // Создание контекстного меню
            CreateContextMenu();

            // Установка контекстного меню для формы и метки
            this.labelTime.ContextMenuStrip = contextMenu;
            this.notifyIcon.ContextMenuStrip = contextMenu;

            this.cbShowDate.CheckedChanged += cbShowDate_CheckedChanged;
            this.cbShowWeekday.CheckedChanged += cbShowWeekday_CheckedChanged;
            // Запуск в правом верхнем углу
            MoveToTopRight();
        }

        private void CreateContextMenu()
        {
            contextMenu = new ContextMenuStrip();

            // Пункты меню
            ToolStripMenuItem showDateItem = new ToolStripMenuItem("Показывать дату");
            showDateItem.CheckOnClick = true;
            showDateItem.Checked = cbShowDate.Checked;
            showDateItem.Click += (s, e) => cbShowDate.Checked = showDateItem.Checked;

            ToolStripMenuItem showWeekdayItem = new ToolStripMenuItem("Показывать день недели");
            showWeekdayItem.CheckOnClick = true;
            showWeekdayItem.Checked = cbShowWeekday.Checked;
            showWeekdayItem.Click += (s, e) => cbShowWeekday.Checked = showWeekdayItem.Checked;

            ToolStripMenuItem showControlsItem = new ToolStripMenuItem("Показать элементы управления");
            showControlsItem.Click += (s, e) => SetVisibility(true);

            ToolStripMenuItem hideControlsItem = new ToolStripMenuItem("Скрыть элементы управления");
            hideControlsItem.Click += (s, e) => SetVisibility(false);

            ToolStripMenuItem topMostItem = new ToolStripMenuItem("Поверх всех окон");
            topMostItem.CheckOnClick = true;
            topMostItem.Checked = this.TopMost;
            topMostItem.Click += (s, e) => this.TopMost = topMostItem.Checked;

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) => Application.Exit();

            // Добавление пунктов в меню
            contextMenu.Items.AddRange(new ToolStripItem[] {
                showDateItem,
                showWeekdayItem,
                new ToolStripSeparator(),
                showControlsItem,
                hideControlsItem,
                new ToolStripSeparator(),
                topMostItem,
                new ToolStripSeparator(),
                exitItem
            });
        }

        private void MoveToTopRight()
        {
            // Получаем размеры экрана
            Screen screen = Screen.PrimaryScreen;
            Rectangle workingArea = screen.WorkingArea;

            // Устанавливаем позицию в правом верхнем углу
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                workingArea.Right - this.Width,
                workingArea.Top
            );
        }

        void SetVisibility(bool visible)
        {
            cbShowDate.Visible = visible;
            cbShowWeekday.Visible = visible;
            btnHideControls.Visible = visible;
            this.ShowInTaskbar = visible;
            this.FormBorderStyle = visible ? FormBorderStyle.FixedSingle : FormBorderStyle.None;
            this.TransparencyKey = visible ? Color.Empty : this.BackColor;

            // Если показываем элементы управления, убедимся что окно не скрыто за границами
            if (visible)
            {
                MoveToTopRight();
            }
        }

        private void timer_Tick(object sender, EventArgs e)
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

            // Обновляем чекбоксы в контекстном меню
            UpdateContextMenuChecks();
        }

        private void UpdateContextMenuChecks()
        {
            // Обновляем состояние чекбоксов в контекстном меню
            foreach (ToolStripMenuItem item in contextMenu.Items)
            {
                if (item.Text == "Показывать дату")
                    item.Checked = cbShowDate.Checked;
                else if (item.Text == "Показывать день недели")
                    item.Checked = cbShowWeekday.Checked;
                else if (item.Text == "Поверх всех окон")
                    item.Checked = this.TopMost;
            }
        }

        private void cbShowDate_CheckedChanged(object sender, EventArgs e)
        {
            UpdateContextMenuChecks();
        }

        private void cbShowWeekday_CheckedChanged(object sender, EventArgs e)
        {
            UpdateContextMenuChecks();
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

        // Обработка нажатия правой кнопки мыши на форме
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Right)
            {
                // Показываем контекстное меню
                contextMenu.Show(this, e.Location);
            }
        }

        // При изменении размера экрана обновляем позицию
        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            // Если окно переместили, можем запомнить это положение
            // или принудительно вернуть в правый верхний угол
            // Раскомментируйте следующую строку, если хотите всегда держать окно в правом верхнем углу
            // MoveToTopRight();
        }

        // Обработка изменения размеров экрана
        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResizeEnd(e);
            MoveToTopRight();
        }
    }
}