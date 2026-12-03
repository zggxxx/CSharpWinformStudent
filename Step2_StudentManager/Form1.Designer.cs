namespace Step2_StudentManager
{
    partial class Form1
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
			components = new System.ComponentModel.Container();
			dgvStudents = new DataGridView();
			contextMenuStrip1 = new ContextMenuStrip(components);
			删除ToolStripMenuItem = new ToolStripMenuItem();
			编辑ToolStripMenuItem = new ToolStripMenuItem();
			btnLoad = new Button();
			lblStatus = new Label();
			tboxName = new TextBox();
			groupBox1 = new GroupBox();
			btnAdd = new Button();
			label2 = new Label();
			label1 = new Label();
			tboxScore = new TextBox();
			((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
			contextMenuStrip1.SuspendLayout();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// dgvStudents
			// 
			dgvStudents.AllowUserToAddRows = false;
			dgvStudents.AllowUserToDeleteRows = false;
			dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvStudents.ContextMenuStrip = contextMenuStrip1;
			dgvStudents.Dock = DockStyle.Top;
			dgvStudents.Location = new Point(0, 0);
			dgvStudents.Name = "dgvStudents";
			dgvStudents.ReadOnly = true;
			dgvStudents.RowHeadersWidth = 72;
			dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvStudents.Size = new Size(746, 275);
			dgvStudents.TabIndex = 0;
			// 
			// contextMenuStrip1
			// 
			contextMenuStrip1.ImageScalingSize = new Size(28, 28);
			contextMenuStrip1.Items.AddRange(new ToolStripItem[] { 删除ToolStripMenuItem, 编辑ToolStripMenuItem });
			contextMenuStrip1.Name = "contextMenuStrip1";
			contextMenuStrip1.Size = new Size(131, 76);
			// 
			// 删除ToolStripMenuItem
			// 
			删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
			删除ToolStripMenuItem.Size = new Size(130, 36);
			删除ToolStripMenuItem.Text = "删除";
			删除ToolStripMenuItem.Click += 删除ToolStripMenuItem_Click;
			// 
			// 编辑ToolStripMenuItem
			// 
			编辑ToolStripMenuItem.Name = "编辑ToolStripMenuItem";
			编辑ToolStripMenuItem.Size = new Size(130, 36);
			编辑ToolStripMenuItem.Text = "编辑";
			编辑ToolStripMenuItem.Click += 编辑ToolStripMenuItem_Click;
			// 
			// btnLoad
			// 
			btnLoad.Location = new Point(12, 301);
			btnLoad.Name = "btnLoad";
			btnLoad.Size = new Size(192, 40);
			btnLoad.TabIndex = 1;
			btnLoad.Text = "从文件加载数据";
			btnLoad.UseVisualStyleBackColor = true;
			btnLoad.Click += btnLoad_Click;
			// 
			// lblStatus
			// 
			lblStatus.AutoSize = true;
			lblStatus.Location = new Point(227, 306);
			lblStatus.Name = "lblStatus";
			lblStatus.Size = new Size(57, 30);
			lblStatus.TabIndex = 2;
			lblStatus.Text = "就绪";
			// 
			// tboxName
			// 
			tboxName.Location = new Point(100, 75);
			tboxName.Name = "tboxName";
			tboxName.Size = new Size(193, 35);
			tboxName.TabIndex = 2;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnAdd);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(tboxScore);
			groupBox1.Controls.Add(tboxName);
			groupBox1.Dock = DockStyle.Bottom;
			groupBox1.Location = new Point(0, 369);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(746, 168);
			groupBox1.TabIndex = 4;
			groupBox1.TabStop = false;
			groupBox1.Text = "添加学生信息";
			// 
			// btnAdd
			// 
			btnAdd.Location = new Point(634, 70);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(100, 44);
			btnAdd.TabIndex = 5;
			btnAdd.Text = "添加";
			btnAdd.UseVisualStyleBackColor = true;
			btnAdd.Click += btnAdd_Click;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(323, 77);
			label2.Name = "label2";
			label2.Size = new Size(57, 30);
			label2.TabIndex = 4;
			label2.Text = "分数";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 77);
			label1.Name = "label1";
			label1.Size = new Size(57, 30);
			label1.TabIndex = 4;
			label1.Text = "姓名";
			// 
			// tboxScore
			// 
			tboxScore.Location = new Point(415, 75);
			tboxScore.Name = "tboxScore";
			tboxScore.Size = new Size(189, 35);
			tboxScore.TabIndex = 3;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(13F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(746, 537);
			Controls.Add(groupBox1);
			Controls.Add(lblStatus);
			Controls.Add(btnLoad);
			Controls.Add(dgvStudents);
			Name = "Form1";
			Text = "Form1";
			((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
			contextMenuStrip1.ResumeLayout(false);
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private DataGridView dgvStudents;
		private Button btnLoad;
		private Label lblStatus;
		private TextBox tboxName;
		private GroupBox groupBox1;
		private Label label2;
		private Label label1;
		private TextBox tboxScore;
		private Button btnAdd;
		private ContextMenuStrip contextMenuStrip1;
		private ToolStripMenuItem 删除ToolStripMenuItem;
		private ToolStripMenuItem 编辑ToolStripMenuItem;
	}
}
