using FinalTask.Models;

namespace FinalTask
{
    partial class TaskCard : UserControl
    {
        public TaskCard(TaskItem task)
        {
            InitializeComponent();

            TitleLabel.Text = task.Title;
            DetailsLabel.Text = $"Due: {task.DueDate:d}\nPriority: {task.Priority}\nStatus: {task.Status}";

            this.BackColor = task.Status switch
            {
                Task_Status.Pending => Color.LightYellow,
                Task_Status.InProgress => Color.LightBlue,
                Task_Status.Completed => Color.LightGreen,
                _ => Color.White
            };
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            TitleLabel = new Label();
            DetailsLabel = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PeachPuff;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(TitleLabel);
            panel1.Controls.Add(DetailsLabel);
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(160, 177);
            panel1.TabIndex = 10;
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Lucida Bright", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.Location = new Point(3, 20);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(82, 17);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "TitleLabel";
            // 
            // DetailsLabel
            // 
            DetailsLabel.AutoSize = true;
            DetailsLabel.Font = new Font("Lucida Bright", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DetailsLabel.Location = new Point(6, 78);
            DetailsLabel.Name = "DetailsLabel";
            DetailsLabel.Size = new Size(83, 15);
            DetailsLabel.TabIndex = 0;
            DetailsLabel.Text = "DetailsLabel";
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "TaskCard";
            Size = new Size(160, 177);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label TitleLabel;
        private Label DetailsLabel;
    }
}
