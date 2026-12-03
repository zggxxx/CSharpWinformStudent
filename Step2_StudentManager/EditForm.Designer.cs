namespace Step2_StudentManager
{
	partial class EditForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			tboxID = new TextBox();
			tboxName = new TextBox();
			tboxScore = new TextBox();
			btnOK = new Button();
			btnCancel = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(52, 84);
			label1.Name = "label1";
			label1.Size = new Size(57, 30);
			label1.TabIndex = 0;
			label1.Text = "姓名";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(52, 25);
			label2.Name = "label2";
			label2.Size = new Size(36, 30);
			label2.TabIndex = 0;
			label2.Text = "ID";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(52, 142);
			label3.Name = "label3";
			label3.Size = new Size(57, 30);
			label3.TabIndex = 0;
			label3.Text = "分数";
			// 
			// tboxID
			// 
			tboxID.Enabled = false;
			tboxID.Location = new Point(159, 22);
			tboxID.Name = "tboxID";
			tboxID.ReadOnly = true;
			tboxID.Size = new Size(175, 35);
			tboxID.TabIndex = 1;
			// 
			// tboxName
			// 
			tboxName.Enabled = false;
			tboxName.Location = new Point(159, 79);
			tboxName.Name = "tboxName";
			tboxName.ReadOnly = true;
			tboxName.Size = new Size(175, 35);
			tboxName.TabIndex = 1;
			// 
			// tboxScore
			// 
			tboxScore.Location = new Point(159, 139);
			tboxScore.Name = "tboxScore";
			tboxScore.Size = new Size(175, 35);
			tboxScore.TabIndex = 1;
			// 
			// btnOK
			// 
			btnOK.Location = new Point(52, 222);
			btnOK.Name = "btnOK";
			btnOK.Size = new Size(100, 44);
			btnOK.TabIndex = 2;
			btnOK.Text = "确定";
			btnOK.UseVisualStyleBackColor = true;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(234, 222);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(100, 44);
			btnCancel.TabIndex = 2;
			btnCancel.Text = "取消";
			btnCancel.UseVisualStyleBackColor = true;
			// 
			// EditForm
			// 
			AutoScaleDimensions = new SizeF(13F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(395, 304);
			Controls.Add(btnCancel);
			Controls.Add(btnOK);
			Controls.Add(tboxScore);
			Controls.Add(tboxName);
			Controls.Add(tboxID);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "EditForm";
			Text = "EditForm";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private TextBox tboxID;
		private TextBox tboxName;
		private TextBox tboxScore;
		private Button btnOK;
		private Button btnCancel;
	}
}