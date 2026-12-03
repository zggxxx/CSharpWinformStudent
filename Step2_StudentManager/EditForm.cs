using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Step2_StudentManager
{
	public partial class EditForm : Form
	{
		private Student _result = new Student();
		public Student Result { get { return _result; } }
		public EditForm(Student editDTO)
		{
			InitializeComponent();
			Student _editDTO =  new Student() { ID = editDTO.ID, Name = editDTO.Name,Score = editDTO.Score };
			BindToUI(_editDTO);
			btnOK.Click += BtnOK_Click;
			btnCancel.Click += BtnCancel_Click;
		}

		private void BtnCancel_Click(object? sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}

		private void BtnOK_Click(object? sender, EventArgs e)
		{
			if (int.TryParse(tboxScore.Text,out var v) && v >= 0  && v <= 100)
			{
				_result.ID = int.Parse(tboxID.Text);
				_result.Name = tboxName.Text;
				_result.Score = int.Parse(tboxScore.Text);
				DialogResult = DialogResult.OK;
			}
			else
			{
				MessageBox.Show("请输入有效整数值，范围：0-100", "错误");
			}
		}

		private void BindToUI(Student editDTO)
		{
			tboxID.Text = editDTO.ID.ToString();
			tboxName.Text = editDTO.Name;
			tboxScore.Text = editDTO.Score.ToString();
		}
	}
}
