namespace FinalTask
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            ManagePage = new TabPage();
            splitTasks = new SplitContainer();
            flowManage = new FlowLayoutPanel();
            TaskManager = new Label();
            pictureBox1 = new PictureBox();
            SaveBtn = new Button();
            cbCategory = new ComboBox();
            DeleteBtn = new Button();
            ClearBtn = new Button();
            cbStatus = new ComboBox();
            cbPriority = new ComboBox();
            dateTimePicker = new DateTimePicker();
            txtDesc = new TextBox();
            txtTitle = new TextBox();
            DashboardPage = new TabPage();
            lblPageInfo = new Label();
            btnPrev = new Button();
            btnNext = new Button();
            StatusChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            flowTasks = new FlowLayoutPanel();
            panelFilters = new Panel();
            GroubPriority = new ComboBox();
            SearchBtn = new Button();
            StatusFilter = new ComboBox();
            txtSearch = new TextBox();
            tabControlMain = new TabControl();
            ManagePage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitTasks).BeginInit();
            splitTasks.Panel1.SuspendLayout();
            splitTasks.Panel2.SuspendLayout();
            splitTasks.SuspendLayout();
            flowManage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            DashboardPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StatusChart).BeginInit();
            panelFilters.SuspendLayout();
            tabControlMain.SuspendLayout();
            SuspendLayout();
            // 
            // ManagePage
            // 
            ManagePage.Controls.Add(splitTasks);
            ManagePage.Location = new Point(4, 24);
            ManagePage.Margin = new Padding(4, 3, 4, 3);
            ManagePage.Name = "ManagePage";
            ManagePage.Padding = new Padding(4, 3, 4, 3);
            ManagePage.Size = new Size(792, 422);
            ManagePage.TabIndex = 1;
            ManagePage.Text = "Manage Tasks";
            ManagePage.UseVisualStyleBackColor = true;
            // 
            // splitTasks
            // 
            splitTasks.Dock = DockStyle.Fill;
            splitTasks.Location = new Point(4, 3);
            splitTasks.Margin = new Padding(4, 3, 4, 3);
            splitTasks.Name = "splitTasks";
            // 
            // splitTasks.Panel1
            // 
            splitTasks.Panel1.Controls.Add(flowManage);
            // 
            // splitTasks.Panel2
            // 
            splitTasks.Panel2.Controls.Add(SaveBtn);
            splitTasks.Panel2.Controls.Add(cbCategory);
            splitTasks.Panel2.Controls.Add(DeleteBtn);
            splitTasks.Panel2.Controls.Add(ClearBtn);
            splitTasks.Panel2.Controls.Add(cbStatus);
            splitTasks.Panel2.Controls.Add(cbPriority);
            splitTasks.Panel2.Controls.Add(dateTimePicker);
            splitTasks.Panel2.Controls.Add(txtDesc);
            splitTasks.Panel2.Controls.Add(txtTitle);
            splitTasks.Size = new Size(784, 416);
            splitTasks.SplitterDistance = 261;
            splitTasks.TabIndex = 0;
            // 
            // flowManage
            // 
            flowManage.BackColor = Color.LightPink;
            flowManage.Controls.Add(TaskManager);
            flowManage.Controls.Add(pictureBox1);
            flowManage.Dock = DockStyle.Fill;
            flowManage.Location = new Point(0, 0);
            flowManage.Margin = new Padding(4, 3, 4, 3);
            flowManage.Name = "flowManage";
            flowManage.Size = new Size(261, 416);
            flowManage.TabIndex = 0;
            // 
            // TaskManager
            // 
            TaskManager.AutoSize = true;
            TaskManager.Font = new Font("Lucida Bright", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskManager.ForeColor = Color.DimGray;
            TaskManager.Location = new Point(4, 0);
            TaskManager.Margin = new Padding(4, 0, 4, 0);
            TaskManager.Name = "TaskManager";
            TaskManager.Padding = new Padding(33, 40, 0, 0);
            TaskManager.Size = new Size(214, 67);
            TaskManager.TabIndex = 0;
            TaskManager.Text = "Task Manager";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2;
            pictureBox1.Location = new Point(28, 72);
            pictureBox1.Margin = new Padding(28, 5, 3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 300);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // SaveBtn
            // 
            SaveBtn.BackColor = Color.BlanchedAlmond;
            SaveBtn.Font = new Font("Lucida Bright", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveBtn.ForeColor = SystemColors.ActiveCaptionText;
            SaveBtn.Location = new Point(28, 290);
            SaveBtn.Margin = new Padding(4, 3, 4, 3);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(458, 38);
            SaveBtn.TabIndex = 8;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = false;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "Studying", "Projects", "Sports", "House Chores", "Meetings" });
            cbCategory.Location = new Point(28, 182);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(458, 23);
            cbCategory.TabIndex = 7;
            cbCategory.Text = "Category";
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = Color.RosyBrown;
            DeleteBtn.Font = new Font("Lucida Bright", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteBtn.ForeColor = SystemColors.ControlLightLight;
            DeleteBtn.Location = new Point(261, 343);
            DeleteBtn.Margin = new Padding(4, 3, 4, 3);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(225, 40);
            DeleteBtn.TabIndex = 6;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // ClearBtn
            // 
            ClearBtn.BackColor = Color.RosyBrown;
            ClearBtn.Font = new Font("Lucida Bright", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClearBtn.ForeColor = SystemColors.ControlLightLight;
            ClearBtn.Location = new Point(28, 343);
            ClearBtn.Margin = new Padding(4, 3, 4, 3);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(225, 40);
            ClearBtn.TabIndex = 5;
            ClearBtn.Text = "Clear";
            ClearBtn.UseVisualStyleBackColor = false;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Pending", "InProgress", "Completed" });
            cbStatus.Location = new Point(261, 233);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(225, 23);
            cbStatus.TabIndex = 4;
            cbStatus.Text = "Status";
            // 
            // cbPriority
            // 
            cbPriority.FormattingEnabled = true;
            cbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cbPriority.Location = new Point(28, 233);
            cbPriority.Margin = new Padding(4, 3, 4, 3);
            cbPriority.Name = "cbPriority";
            cbPriority.Size = new Size(225, 23);
            cbPriority.TabIndex = 3;
            cbPriority.Text = "Priority";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(28, 134);
            dateTimePicker.Margin = new Padding(4, 3, 4, 3);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(458, 22);
            dateTimePicker.TabIndex = 2;
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(28, 81);
            txtDesc.Margin = new Padding(4, 3, 4, 3);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.PlaceholderText = "Description";
            txtDesc.Size = new Size(458, 28);
            txtDesc.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(28, 35);
            txtTitle.Margin = new Padding(4, 3, 4, 3);
            txtTitle.MaxLength = 37000;
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Title";
            txtTitle.Size = new Size(458, 22);
            txtTitle.TabIndex = 0;
            // 
            // DashboardPage
            // 
            DashboardPage.Controls.Add(lblPageInfo);
            DashboardPage.Controls.Add(btnPrev);
            DashboardPage.Controls.Add(btnNext);
            DashboardPage.Controls.Add(StatusChart);
            DashboardPage.Controls.Add(flowTasks);
            DashboardPage.Controls.Add(panelFilters);
            DashboardPage.Location = new Point(4, 24);
            DashboardPage.Margin = new Padding(4, 3, 4, 3);
            DashboardPage.Name = "DashboardPage";
            DashboardPage.Size = new Size(792, 422);
            DashboardPage.TabIndex = 3;
            DashboardPage.Text = "Dashboard";
            DashboardPage.UseVisualStyleBackColor = true;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(622, 377);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(42, 15);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "label1";
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(582, 377);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(24, 22);
            btnPrev.TabIndex = 0;
            btnPrev.TextAlign = ContentAlignment.TopCenter;
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click_1;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(709, 377);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(24, 22);
            btnNext.TabIndex = 6;
            btnNext.TextAlign = ContentAlignment.TopCenter;
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click_1;
            // 
            // StatusChart
            // 
            chartArea1.Name = "ChartArea1";
            StatusChart.ChartAreas.Add(chartArea1);
            StatusChart.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            StatusChart.Legends.Add(legend1);
            StatusChart.Location = new Point(510, 53);
            StatusChart.Margin = new Padding(4, 3, 4, 3);
            StatusChart.Name = "StatusChart";
            StatusChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.YValuesPerPoint = 4;
            StatusChart.Series.Add(series1);
            StatusChart.Size = new Size(282, 369);
            StatusChart.TabIndex = 5;
            StatusChart.Text = "chart1";
            // 
            // flowTasks
            // 
            flowTasks.Cursor = Cursors.No;
            flowTasks.Dock = DockStyle.Left;
            flowTasks.Location = new Point(0, 53);
            flowTasks.Margin = new Padding(4, 3, 4, 3);
            flowTasks.Name = "flowTasks";
            flowTasks.Size = new Size(510, 369);
            flowTasks.TabIndex = 4;
            // 
            // panelFilters
            // 
            panelFilters.Controls.Add(GroubPriority);
            panelFilters.Controls.Add(SearchBtn);
            panelFilters.Controls.Add(StatusFilter);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 0);
            panelFilters.Margin = new Padding(4, 3, 4, 3);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(792, 53);
            panelFilters.TabIndex = 3;
            // 
            // GroubPriority
            // 
            GroubPriority.FormattingEnabled = true;
            GroubPriority.Location = new Point(592, 15);
            GroubPriority.Margin = new Padding(4, 3, 4, 3);
            GroubPriority.Name = "GroubPriority";
            GroubPriority.Size = new Size(80, 23);
            GroubPriority.TabIndex = 4;
            GroubPriority.Text = "Priority";
            GroubPriority.SelectedIndexChanged += GroubPriority_SelectedIndexChanged;
            // 
            // SearchBtn
            // 
            SearchBtn.BackColor = Color.MediumAquamarine;
            SearchBtn.Location = new Point(678, 15);
            SearchBtn.Margin = new Padding(4, 3, 4, 3);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.Size = new Size(102, 23);
            SearchBtn.TabIndex = 2;
            SearchBtn.Text = "Search";
            SearchBtn.UseVisualStyleBackColor = false;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // StatusFilter
            // 
            StatusFilter.FormattingEnabled = true;
            StatusFilter.Location = new Point(506, 15);
            StatusFilter.Margin = new Padding(4, 3, 4, 3);
            StatusFilter.Name = "StatusFilter";
            StatusFilter.Size = new Size(80, 23);
            StatusFilter.TabIndex = 1;
            StatusFilter.Text = "Status";
            StatusFilter.SelectedIndexChanged += StatusFilter_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(4, 15);
            txtSearch.Margin = new Padding(4, 3, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search";
            txtSearch.Size = new Size(492, 22);
            txtSearch.TabIndex = 0;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(DashboardPage);
            tabControlMain.Controls.Add(ManagePage);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Lucida Bright", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Margin = new Padding(4, 3, 4, 3);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(800, 450);
            tabControlMain.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlMain);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            Text = "My Tasks";
            Load += MainForm_Load;
            ManagePage.ResumeLayout(false);
            splitTasks.Panel1.ResumeLayout(false);
            splitTasks.Panel2.ResumeLayout(false);
            splitTasks.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitTasks).EndInit();
            splitTasks.ResumeLayout(false);
            flowManage.ResumeLayout(false);
            flowManage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            DashboardPage.ResumeLayout(false);
            DashboardPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)StatusChart).EndInit();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            tabControlMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage ManagePage;
        private SplitContainer splitTasks;
        private FlowLayoutPanel flowManage;
        private Label TaskManager;
        private Button SaveBtn;
        private ComboBox cbCategory;
        private Button DeleteBtn;
        private Button ClearBtn;
        private ComboBox cbStatus;
        private ComboBox cbPriority;
        private DateTimePicker dateTimePicker;
        private TextBox txtDesc;
        private TextBox txtTitle;
        private TabPage DashboardPage;
        private System.Windows.Forms.DataVisualization.Charting.Chart StatusChart;
        private FlowLayoutPanel flowTasks;
        private Panel panelFilters;
        private ComboBox GroubPriority;
        private Button SearchBtn;
        private ComboBox StatusFilter;
        private TextBox txtSearch;
        private TabControl tabControlMain;
        private PictureBox pictureBox1;
        private Button btnNext;
        private Button btnPrev;
        private Label lblPageInfo;
    }
}
