using FinalTask.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FinalTask
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Shown += MainForm_Shown; // <-- triggers after form is visible

        }
        private void MainForm_Shown(object sender, EventArgs e)
        {
            CheckOverdueTasks(); // Now it shows after the form appears
        }


        private int? SelectedTaskId = null;

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Status ComboBox
            StatusFilter.Items.Add("All");
            StatusFilter.Items.Add(Task_Status.Pending.ToString());
            StatusFilter.Items.Add(Task_Status.InProgress.ToString());
            StatusFilter.Items.Add(Task_Status.Completed.ToString());
            StatusFilter.SelectedIndex = 0;

            // Priority ComboBox
            GroubPriority.Items.Add("All");
            GroubPriority.Items.Add(Task_Priority.Low.ToString());
            GroubPriority.Items.Add(Task_Priority.Medium.ToString());
            GroubPriority.Items.Add(Task_Priority.High.ToString());
            GroubPriority.SelectedIndex = 0;

            cbStatus.DataSource = Enum.GetValues(typeof(Task_Status));
            cbPriority.DataSource = Enum.GetValues(typeof(Task_Priority));

            DashboardPage.BackColor = Color.FloralWhite;
            ManagePage.BackColor = Color.FloralWhite;
            flowManage.BackColor = Color.FromArgb(252, 228, 236);
            SearchBtn.BackColor = Color.FromArgb(199, 255, 236);


            StylePaginationButton(btnPrev);
            StylePaginationButton(btnNext);


            ApplyManageFormStyles(ManagePage); 

            LoadCategories();
            LoadTasks();
            LoadChart();

        }

        private int currentPage = 1;
        private int pageSize = 4; // number of tasks per page
        private int totalPages = 1;


        private void LoadTasks()
        {
            flowTasks.Controls.Clear();

            using (var db = new TaskContext())
            {
                var tasks = db.Tasks.OrderBy(t => t.DueDate).ToList();

                // Apply Status filter
                string statusFilter = StatusFilter.SelectedItem?.ToString();
                if (statusFilter != null && statusFilter != "All" &&
                    Enum.TryParse<Task_Status>(statusFilter, out var status))
                {
                    tasks = tasks.Where(t => t.Status == status).ToList();
                }

                // Apply Priority filter
                string priorityFilter = GroubPriority.SelectedItem?.ToString();
                if (priorityFilter != null && priorityFilter != "All" &&
                    Enum.TryParse<Task_Priority>(priorityFilter, out var priority))
                {
                    tasks = tasks.Where(t => t.Priority == priority).ToList();
                }

                totalPages = (int)Math.Ceiling(tasks.Count / (double)pageSize);
                if (currentPage > totalPages) currentPage = totalPages;
                if (currentPage < 1) currentPage = 1;

                var pagedTasks = tasks
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                foreach (var task in pagedTasks)
                    flowTasks.Controls.Add(CreateTaskCard(task));
            }

            UpdatePaginationLabel();
        }
        
        private void CheckOverdueTasks()
        {
            using (var db = new TaskContext())
            {
                var overdueTasks = db.Tasks
                                     .Where(t => t.Status != Task_Status.Completed && t.DueDate < DateTime.Now)
                                     .ToList();

                if (overdueTasks.Count > 0)
                {
                    string message = "You have overdue tasks:\n\n";
                    foreach (var task in overdueTasks)
                    {
                        message += $"- {task.Title}, Due: {task.DueDate:MMM dd, yyyy}\n";
                    }

                    MessageBox.Show(message, "Overdue Tasks Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void StylePaginationButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(252, 228, 236); // pastel green like your SearchBtn
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.Black;
            //btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn.Height = 15;
            btn.Width = 15;
            btn.Cursor = Cursors.Hand;

            // Center text properly
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.AutoSize = false;
            btnPrev.Text = "◀"; // left arrow
            btnNext.Text = "▶"; // right arrow

            btnPrev.TextAlign = ContentAlignment.MiddleCenter;
            btnNext.TextAlign = ContentAlignment.MiddleCenter;
            btnPrev.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnNext.Font = new Font("Segoe UI", 14, FontStyle.Bold);


            btn.Padding = new Padding(0); // remove any padding that could offset text
        }


        private void btnPrev_Click_1(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadTasks();
            }
        }



        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadTasks();
            }

        }

        private void UpdatePaginationLabel()
        {
            lblPageInfo.Text = $"Page {currentPage} / {totalPages}";
        }

        private void LoadChart()
        {
            StatusChart.Series.Clear();
            StatusChart.ChartAreas.Clear();
            StatusChart.Legends.Clear();

            StatusChart.ChartAreas.Add(new ChartArea("MainArea"));
            StatusChart.Legends.Add(new Legend("MainLegend"));
            StatusChart.Legends[0].Docking = Docking.Right;

            StatusChart.Titles.Clear();
            StatusChart.Titles.Add("Task Status Report");
            StatusChart.Titles[0].Font = new Font("Segoe UI", 14, FontStyle.Bold);
            StatusChart.Titles[0].ForeColor = Color.DimGray;

            StatusChart.ChartAreas[0].Position = new ElementPosition(0, 10, 100, 100);
            StatusChart.ChartAreas[0].InnerPlotPosition = new ElementPosition(15, 10, 70, 70);

            var series = new Series("Tasks")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };
            StatusChart.Series.Add(series);

            using (var db = new TaskContext())
            {
                var stats = db.Tasks
                              .GroupBy(t => t.Status)
                              .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                              .ToList();

                foreach (var s in stats)
                    series.Points.AddXY(s.Status, s.Count);
            }

            StatusChart.Update();
            StatusChart.Invalidate();
        }

        private void LoadCategories()
        {
            using (var db = new TaskContext())
            {
                var categories = db.Categories.OrderBy(c => c.Name).ToList();

                cbCategory.DataSource = categories;
                cbCategory.DisplayMember = "Name";
                cbCategory.ValueMember = "Id";
            }
        }

        private void MakeRounded(Control control, int radius = 15)
        {
            if (control.Width == 0 || control.Height == 0) return;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            control.Region = new Region(path);
        }

        private void ApplyTheme(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Label lbl)
                    lbl.ForeColor = Color.DimGray;

                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(225, 245, 254);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.Black;
                }

                if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }

                if (ctrl is ComboBox combo)
                {
                    combo.BackColor = Color.White;
                    combo.DropDownStyle = ComboBoxStyle.DropDownList;
                }

                if (ctrl.HasChildren)
                    ApplyTheme(ctrl);
            }
        }

        private Panel CreateTaskCard(TaskItem task)
        {
            Panel card = new Panel
            {
                Width = 220,
                Height = 150,
                Margin = new Padding(15),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Tag = task.Id
            };

            card.Resize += (s, e) => MakeRounded(card, 20);

            card.BackColor = task.Status switch
            {
                //Task_Status.Pending when task.DueDate < DateTime.Now => Color.FromArgb(255, 200, 200), // red-ish for overdue
                Task_Status.Pending => Color.FromArgb(252, 228, 236),
                Task_Status.InProgress => Color.FromArgb(225, 190, 231),
                Task_Status.Completed => Color.FromArgb(199, 255, 236),
                _ => Color.White
            };


            Label lblTitle = new Label
            {
                Text = task.Title,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.Black,
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblDetails = new Label
            {
                Text = $"Due: {task.DueDate:MMM dd, yyyy}\n" +
                       $"Priority: {task.Priority}\n" +
                       $"Status: {task.Status}",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.DimGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel statusBarT = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FloralWhite
            };

            card.Controls.Add(lblDetails);
            card.Controls.Add(lblTitle);
            card.Controls.Add(statusBarT);

            void CardDoubleClick(object sender, EventArgs e)
            {
                var choice = MessageBox.Show(
                    "Do you want to Edit or Delete this task?",
                    "Task Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1
                );

                if (choice == DialogResult.Yes)
                {
                    LoadTaskIntoForm(task);
                    tabControlMain.SelectedTab = ManagePage;
                    ClearBtn.Visible = true;
                }
                else if (choice == DialogResult.No)
                {
                    var confirm = MessageBox.Show(
                        "Are you sure you want to delete this task?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (confirm == DialogResult.Yes)
                    {
                        DeleteTask(task.Id);
                        tabControlMain.SelectedTab = ManagePage;
                    }
                }
            }

            card.DoubleClick += CardDoubleClick;
            foreach (Control child in card.Controls)
            {
                child.DoubleClick += CardDoubleClick;
            }

            return card;
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.ToLower();

            using (var db = new TaskContext())
            {
                var tasks = db.Tasks
                              .Where(t => t.Title.ToLower().Contains(query) ||
                                          t.Description.ToLower().Contains(query))
                              .OrderBy(t => t.DueDate)
                              .ToList();

                flowTasks.Controls.Clear();
                foreach (var task in tasks)
                    flowTasks.Controls.Add(CreateTaskCard(task));
            }
        }

        private void StatusFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadTasks();
        private void GroubPriority_SelectedIndexChanged(object sender, EventArgs e) => LoadTasks();

        private void ClearForm()
        {
            txtTitle.Text = "";
            txtDesc.Text = "";
            cbStatus.SelectedIndex = 0;
            cbPriority.SelectedIndex = 0;
            dateTimePicker.Value = DateTime.Now;

            if (cbCategory.Items.Count > 0)
                cbCategory.SelectedIndex = 0;

            SelectedTaskId = null;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            using (var db = new TaskContext())
            {
                if (SelectedTaskId == null)
                {
                    var task = new TaskItem
                    {
                        Title = txtTitle.Text,
                        Description = txtDesc.Text,
                        DueDate = dateTimePicker.Value,
                        Status = (Task_Status)cbStatus.SelectedItem,
                        Priority = (Task_Priority)cbPriority.SelectedItem,
                        CategoryId = (int)cbCategory.SelectedValue,
                        UserId = 1
                    };
                    db.Tasks.Add(task);
                }
                else
                {
                    var task = db.Tasks.FirstOrDefault(t => t.Id == SelectedTaskId);
                    if (task != null)
                    {
                        task.Title = txtTitle.Text;
                        task.Description = txtDesc.Text;
                        task.DueDate = dateTimePicker.Value;
                        task.Status = (Task_Status)cbStatus.SelectedItem;
                        task.Priority = (Task_Priority)cbPriority.SelectedItem;
                        task.CategoryId = (int)cbCategory.SelectedValue;
                    }
                }
                db.SaveChanges();
            }

            LoadTasks();
            ClearForm();
        }

        private void LoadTaskIntoForm(TaskItem task)
        {
            SelectedTaskId = task.Id;
            txtTitle.Text = task.Title;
            txtDesc.Text = task.Description;
            dateTimePicker.Value = task.DueDate;
            cbStatus.SelectedItem = task.Status;
            cbPriority.SelectedItem = task.Priority;

            if (cbCategory.Items.Count > 0)
                cbCategory.SelectedValue = task.CategoryId;
        }

        private void StyleLabel(Label lbl)
        {
            lbl.ForeColor = Color.DimGray;
            lbl.AutoSize = true;
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Height = 30;
        }

        private void StyleComboBox(ComboBox combo)
        {
            combo.BackColor = Color.White;
            combo.ForeColor = Color.Black;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Height = 30;
        }

        private void ApplyManageFormStyles(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Label lbl) StyleLabel(lbl);
                if (ctrl is TextBox txt) StyleTextBox(txt);
                if (ctrl is ComboBox combo) StyleComboBox(combo);

                if (ctrl.HasChildren)
                    ApplyManageFormStyles(ctrl);
            }
        }

        // --- FIXED DELETE ---
        private void DeleteTask(int taskId)
        {
            using (var db = new TaskContext())
            {
                var task = db.Tasks.FirstOrDefault(t => t.Id == taskId);
                if (task != null)
                {
                    db.Tasks.Remove(task);
                    db.SaveChanges();
                }
                else
                {
                    MessageBox.Show($"Task with ID {taskId} not found!", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            LoadTasks();
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (SelectedTaskId == null)
            {
                MessageBox.Show("Please select a task to delete first!", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this task?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                DeleteTask(SelectedTaskId.Value);
                ClearForm(); // optional, clears form after deletion
            }
        }
    }
}
