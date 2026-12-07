using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MyNotes
{
    public class NoteItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Header { get; set; }
        public string TextContent { get; set; }
        public bool IsActiveTask { get; set; }
        public DateTime? TargetDate { get; set; }
        public List<string> ItemTags { get; set; } = new List<string>();
        public string AttachedImagePath { get; set; }
        public List<SubTask> SubTasksList { get; set; } = new List<SubTask>();
    }

    public class SubTask
    {
        public string TaskText { get; set; }
        public bool Completed { get; set; }
    }

    public partial class Form1 : Form
    {
        private List<NoteItem> todoItems = new List<NoteItem>();

        private TabControl mainTabs;
        private TabPage pageDashboard;
        private TabPage pageCalendarView;
        private Panel scrollContainer;
        private ComboBox filterTypeBox;
        private TextBox searchTagBox;
        private Button upScrollBtn;
        private Button downScrollBtn;
        private MonthCalendar tasksCalendar;
        private Panel dayTasksPanel;

        private TextBox inputHeaderBox;
        private TextBox inputTextContentBox;
        private CheckBox inputIsTaskCheck;
        private DateTimePicker inputDatePicker;
        private TextBox inputTagsBox;
        private Button createItemBtn;

        private Color bgWindow = Color.FromArgb(30, 30, 30);
        private Color bgCard = Color.FromArgb(45, 45, 48);
        private Color textMain = Color.White;
        private Font mainFont = new Font("Segoe UI", 10F, FontStyle.Regular);

        public Form1()
        {
            this.Size = new Size(540, 800);
            this.Text = "Персональный менеджер заметок";
            this.BackColor = bgWindow;

            BuildApplicationInterface();
            FillDefaultData();
            UpdateDashboardItems();
        }

        private void BuildApplicationInterface()
        {
            mainTabs = new TabControl { Dock = DockStyle.Fill };
            pageDashboard = new TabPage { Text = "Заметки и Задачи", BackColor = bgWindow };
            pageCalendarView = new TabPage { Text = "Календарный план", BackColor = bgWindow };
            mainTabs.TabPages.Add(pageDashboard);
            mainTabs.TabPages.Add(pageCalendarView);
            this.Controls.Add(mainTabs);

            Panel topCreatePanel = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = bgCard, BorderStyle = BorderStyle.FixedSingle };

            inputHeaderBox = new TextBox { Location = new Point(15, 10), Width = 180, Text = "Заголовок..." };
            inputHeaderBox.ForeColor = Color.DarkGray;
            inputHeaderBox.BackColor = bgCard;
            inputHeaderBox.Enter += (s, e) => { if (inputHeaderBox.Text == "Заголовок...") { inputHeaderBox.Text = ""; inputHeaderBox.ForeColor = textMain; } };
            inputHeaderBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(inputHeaderBox.Text)) { inputHeaderBox.Text = "Заголовок..."; inputHeaderBox.ForeColor = Color.DarkGray; } };

            inputTextContentBox = new TextBox { Location = new Point(15, 40), Width = 180, Height = 55, Text = "Текст заметки...", Multiline = true };
            inputTextContentBox.ForeColor = Color.DarkGray;
            inputTextContentBox.BackColor = bgCard;
            inputTextContentBox.Enter += (s, e) => { if (inputTextContentBox.Text == "Текст заметки...") { inputTextContentBox.Text = ""; inputTextContentBox.ForeColor = textMain; } };
            inputTextContentBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(inputTextContentBox.Text)) { inputTextContentBox.Text = "Текст заметки..."; inputTextContentBox.ForeColor = Color.DarkGray; } };

            inputIsTaskCheck = new CheckBox { Text = "Это задача с дедлайном", Location = new Point(210, 10), Width = 180, ForeColor = textMain };
            inputDatePicker = new DateTimePicker { Location = new Point(210, 40), Width = 180, Format = DateTimePickerFormat.Short };

            inputTagsBox = new TextBox { Location = new Point(210, 75), Width = 180, Text = "Теги (через запятую)..." };
            inputTagsBox.ForeColor = Color.DarkGray;
            inputTagsBox.BackColor = bgCard;
            inputTagsBox.Enter += (s, e) => { if (inputTagsBox.Text == "Теги (через запятую)...") { inputTagsBox.Text = ""; inputTagsBox.ForeColor = textMain; } };
            inputTagsBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(inputTagsBox.Text)) { inputTagsBox.Text = "Теги (через запятую)..."; inputTagsBox.ForeColor = Color.DarkGray; } };

            createItemBtn = new Button { Text = "Добавить запись", Location = new Point(15, 105), Width = 375, Height = 28, BackColor = Color.FromArgb(0, 122, 204), ForeColor = textMain, FlatStyle = FlatStyle.Flat };
            createItemBtn.Click += OnCreateItemClick;

            topCreatePanel.Controls.Add(inputHeaderBox);
            topCreatePanel.Controls.Add(inputTextContentBox);
            topCreatePanel.Controls.Add(inputIsTaskCheck);
            topCreatePanel.Controls.Add(inputDatePicker);
            topCreatePanel.Controls.Add(inputTagsBox);
            topCreatePanel.Controls.Add(createItemBtn);
            pageDashboard.Controls.Add(topCreatePanel);

            Panel middleFilterPanel = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = bgCard };
            filterTypeBox = new ComboBox { Location = new Point(15, 10), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            filterTypeBox.Items.AddRange(new string[] { "Все записи", "Только заметки", "Только задачи" });
            filterTypeBox.SelectedIndex = 0;
            filterTypeBox.SelectedIndexChanged += (s, e) => UpdateDashboardItems();

            searchTagBox = new TextBox { Location = new Point(210, 10), Width = 180, Text = "Фильтр по тегам..." };
            searchTagBox.ForeColor = Color.DarkGray;
            searchTagBox.BackColor = bgCard;
            searchTagBox.Enter += (s, e) => { if (searchTagBox.Text == "Фильтр по тегам...") { searchTagBox.Text = ""; searchTagBox.ForeColor = textMain; } };
            searchTagBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(searchTagBox.Text)) { searchTagBox.Text = "Фильтр по тегам..."; searchTagBox.ForeColor = Color.DarkGray; } };
            searchTagBox.TextChanged += (s, e) => UpdateDashboardItems();

            middleFilterPanel.Controls.Add(filterTypeBox);
            middleFilterPanel.Controls.Add(searchTagBox);
            pageDashboard.Controls.Add(middleFilterPanel);
            middleFilterPanel.BringToFront();

            scrollContainer = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            scrollContainer.Scroll += OnContainerScroll;
            pageDashboard.Controls.Add(scrollContainer);
            scrollContainer.BringToFront();

            upScrollBtn = new Button { Text = "▲ Наверх", Size = new Size(110, 32), BackColor = bgCard, ForeColor = textMain, FlatStyle = FlatStyle.Flat, Visible = false };
            downScrollBtn = new Button { Text = "▼ В самый конец", Size = new Size(110, 32), BackColor = bgCard, ForeColor = textMain, FlatStyle = FlatStyle.Flat, Visible = false };

            upScrollBtn.Click += (s, e) => { scrollContainer.VerticalScroll.Value = scrollContainer.VerticalScroll.Minimum; scrollContainer.PerformLayout(); upScrollBtn.Visible = false; };
            downScrollBtn.Click += (s, e) => { scrollContainer.VerticalScroll.Value = scrollContainer.VerticalScroll.Maximum; scrollContainer.PerformLayout(); downScrollBtn.Visible = false; };

            upScrollBtn.Location = new Point((this.Width - 130) / 2, 160);
            downScrollBtn.Location = new Point((this.Width - 130) / 2, this.Height - 130);

            pageDashboard.Controls.Add(upScrollBtn);
            pageDashboard.Controls.Add(downScrollBtn);
            upScrollBtn.BringToFront();
            downScrollBtn.BringToFront();

            tasksCalendar = new MonthCalendar { Location = new Point(15, 15) };
            tasksCalendar.DateChanged += OnCalendarDateChanged;
            dayTasksPanel = new Panel { Location = new Point(240, 15), Size = new Size(240, 220), AutoScroll = true };

            pageCalendarView.Controls.Add(tasksCalendar);
            pageCalendarView.Controls.Add(dayTasksPanel);
        }

        private void OnCreateItemClick(object sender, EventArgs e)
        {
            string header = inputHeaderBox.Text == "Заголовок..." ? "Новая запись" : inputHeaderBox.Text;
            string text = inputTextContentBox.Text == "Текст заметки..." ? "" : inputTextContentBox.Text;

            var tags = new List<string>();
            if (inputTagsBox.Text != "Теги (через запятую)..." && !string.IsNullOrWhiteSpace(inputTagsBox.Text))
            {
                tags = inputTagsBox.Text.Split(',').Select(t => t.Trim()).Where(t => !string.IsNullOrEmpty(t)).ToList();
            }

            var newItem = new NoteItem
            {
                Header = header,
                TextContent = text,
                IsActiveTask = inputIsTaskCheck.Checked,
                TargetDate = inputIsTaskCheck.Checked ? (DateTime?)inputDatePicker.Value : null,
                ItemTags = tags
            };

            if (newItem.IsActiveTask)
            {
                newItem.SubTasksList.Add(new SubTask { TaskText = "Выполнить первый этап", Completed = false });
            }

            todoItems.Insert(0, newItem);

            inputHeaderBox.Text = "Заголовок..."; inputHeaderBox.ForeColor = Color.DarkGray;
            inputTextContentBox.Text = "Текст заметки..."; inputTextContentBox.ForeColor = Color.DarkGray;
            inputTagsBox.Text = "Теги (через запятую)..."; inputTagsBox.ForeColor = Color.DarkGray;
            inputIsTaskCheck.Checked = false;
            UpdateDashboardItems();
        }
        private void FillDefaultData()
        {
            var task1 = new NoteItem
            {
                Header = "Подготовка отчета по практике",
                TextContent = "Собрать материалы, проверить текстовые файлы и таблицы",
                IsActiveTask = true,
                TargetDate = DateTime.Today,
                ItemTags = new List<string> { "учеба", "документы" }
            };
            task1.SubTasksList.Add(new SubTask { TaskText = "Оформить титульный лист", Completed = true });
            task1.SubTasksList.Add(new SubTask { TaskText = "Написать введение", Completed = false });
            task1.SubTasksList.Add(new SubTask { TaskText = "Добавить графики и таблицы", Completed = false });
            todoItems.Add(task1);
            for (int i = 1; i <= 5; i++)
            {
                todoItems.Add(new NoteItem
                {
                    Header = $"Рабочая заметка №{i}",
                    TextContent = $"Служебный текст архивной записи для тестирования вертикальной прокрутки списка {i}.",
                    IsActiveTask = false
                });
            }
        }
        private void UpdateDashboardItems()
        {
            scrollContainer.Controls.Clear();
            string activeFilter = filterTypeBox.SelectedItem?.ToString() ?? "Все записи";
            string searchTag = searchTagBox.Text == "Фильтр по тегам..." ? "" : searchTagBox.Text.Trim().ToLower();
            var filteredList = todoItems.Where(item => {
                if (activeFilter == "Только задачи" && !item.IsActiveTask) return false;
                if (activeFilter == "Только заметки" && item.IsActiveTask) return false;
                if (!string.IsNullOrEmpty(searchTag) && !item.ItemTags.Any(t => t.ToLower().Contains(searchTag))) return false;
                return true;
            }).ToList();
            int currentY = 15;
            foreach (var item in filteredList)
            {
                Control cardControl = RenderNoteCard(item);
                cardControl.Top = currentY;
                cardControl.Left = 15;
                cardControl.Width = scrollContainer.Width - 30;
                scrollContainer.Controls.Add(cardControl);
                currentY += cardControl.Height + 15;
            }
        }
        private Control RenderNoteCard(NoteItem item)
        {
            Panel cardPanel = new Panel { BackColor = bgCard, ForeColor = textMain, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(12) };
            TextBox titleBox = new TextBox { Text = item.Header, Font = new Font(mainFont, FontStyle.Bold), Top = 8, Left = 12, Width = 410, BackColor = bgCard, ForeColor = textMain, BorderStyle = BorderStyle.None };
            titleBox.TextChanged += (s, e) => item.Header = titleBox.Text;
            cardPanel.Controls.Add(titleBox);
            TextBox contentBox = new TextBox { Text = item.TextContent, Top = 32, Left = 12, Width = 410, Height = 45, Multiline = true, BackColor = bgCard, ForeColor = textMain, BorderStyle = BorderStyle.None };
            contentBox.TextChanged += (s, e) => item.TextContent = contentBox.Text;
            cardPanel.Controls.Add(contentBox);
            int currentControlTop = 80;
            if (item.SubTasksList.Count > 0)
            {
                var activeSubTasks = item.SubTasksList.Where(x => !x.Completed).ToList();
                var doneSubTasks = item.SubTasksList.Where(x => x.Completed).ToList();
                foreach (var sub in activeSubTasks)
                {
                    CheckBox chk = new CheckBox { Text = sub.TaskText, Checked = false, Top = currentControlTop, Left = 16, AutoSize = true };
                    chk.CheckedChanged += (s, e) => { sub.Completed = chk.Checked; UpdateDashboardItems(); };
                    cardPanel.Controls.Add(chk);
                    currentControlTop += 26;
                }
                if (activeSubTasks.Count > 0 && doneSubTasks.Count > 0)
                {
                    Panel linePanel = new Panel { BackColor = Color.DimGray, Height = 2, Top = currentControlTop + 5, Left = 16, Width = 360 };
                    cardPanel.Controls.Add(linePanel);
                    currentControlTop += 14;
                }
                foreach (var sub in doneSubTasks)
                {
                    CheckBox chk = new CheckBox { Checked = true, Top = currentControlTop, Left = 16, AutoSize = true, Text = sub.TaskText };
                    chk.Font = new Font(mainFont, FontStyle.Strikeout);
                    chk.ForeColor = Color.DarkGray;
                    chk.CheckedChanged += (s, e) => { sub.Completed = chk.Checked; UpdateDashboardItems(); };
                    cardPanel.Controls.Add(chk);
                    currentControlTop += 26;
                }
            }
            if (item.IsActiveTask && item.TargetDate.HasValue)
            {
                Label dateLabel = new Label { Text = $"Срок до: {item.TargetDate.Value.ToShortDateString()}", ForeColor = Color.LightSalmon, Top = currentControlTop, Left = 12, AutoSize = true };
                cardPanel.Controls.Add(dateLabel);
                currentControlTop += 22;
            }
            cardPanel.Height = currentControlTop + 12;
            return cardPanel;
        }
        private void OnContainerScroll(object sender, ScrollEventArgs e)
        {
            upScrollBtn.Visible = scrollContainer.VerticalScroll.Value > 35;
            downScrollBtn.Visible = scrollContainer.VerticalScroll.Value < (scrollContainer.VerticalScroll.Maximum - scrollContainer.Height - 35);
        }
        private void OnCalendarDateChanged(object sender, DateRangeEventArgs e)
        {
            dayTasksPanel.Controls.Clear();
            DateTime pickedDate = tasksCalendar.SelectionStart.Date;
            var dayTasks = todoItems.Where(x => x.IsActiveTask && x.TargetDate.HasValue && x.TargetDate.Value.Date == pickedDate).ToList();
            int nextY = 8;
            foreach (var currentTask in dayTasks)
            {
                Label itemLabel = new Label { Text = $"• {currentTask.Header}", ForeColor = textMain, Top = nextY, Left = 8, AutoSize = true };
                dayTasksPanel.Controls.Add(itemLabel);
                nextY += 22;
            }
            if (dayTasks.Count == 0)
            {
                Label emptyLabel = new Label { Text = "Запланированных задач нет", ForeColor = Color.DarkGray, Top = nextY, Left = 8, AutoSize = true };
                dayTasksPanel.Controls.Add(emptyLabel);
            }
        }
    }
}