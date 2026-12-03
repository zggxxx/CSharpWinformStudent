using System.ComponentModel;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace Step2_StudentManager
{
	public partial class Form1 : Form
	{
		private readonly string jsonFile = Environment.CurrentDirectory + "\\students.json";
		private readonly BindingSource bs = [];
		private readonly BindingList<Student> bindingStudents = [];
		private readonly IProgress<List<Student>> updateStudents;

		private const string REG_NAME = "(^[A-Z][a-z]+$)|(^[\u4E00-\u9FFF]+$)";

		private bool loaded = false;
		
		public Form1()
		{
			InitializeComponent();
			bs.DataSource = bindingStudents;
			dgvStudents.DataSource = bs;
			updateStudents = new Progress<List<Student>>((batch) =>
			{
				bindingStudents.RaiseListChangedEvents = false;
				try
				{
					bindingStudents.Clear();
					foreach (var item in batch)
					{
						bindingStudents.Add(item);
					}
				}
				finally
				{
					bindingStudents.RaiseListChangedEvents = true;
					var bs = dgvStudents.DataSource as BindingSource;
					if (bs != null)
					{
						bs.ResetBindings(false);
					}
					else
					{
						dgvStudents.Refresh();
					}
					lblStatus.Text = $"加载完成，共 {bindingStudents.Count} 条数据";
				}

			});
		}

		private async void btnLoad_Click(object sender, EventArgs e)
		{
			btnLoad.Enabled = false;
			lblStatus.Text = "正在加载数据，请稍后...";
			try
			{
				updateStudents.Report(await LoadStudents());
				loaded = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "错误");
				lblStatus.Text = "加载失败";
			}
			finally
			{
				btnLoad.Enabled = true;
			}
		}
		private async Task<List<Student>> LoadStudents()
		{
			List<Student> students;
			using (var fs = new FileStream(jsonFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				students = await JsonSerializer.DeserializeAsync<List<Student>>(fs) ?? [];
			}
			return students;
		}
		private async Task SaveStudents<T>(T t)
		{
			using var fs = new FileStream(jsonFile, FileMode.Create, FileAccess.Write);
			await JsonSerializer.SerializeAsync<T>(fs, t, new JsonSerializerOptions { WriteIndented = true });
		}
		private async Task<int> AddStudent(Student student)
		{
			student.ID = bindingStudents.Count == 0 ? 1 : bindingStudents.Max(x => x.ID) + 1;
			var list = bindingStudents.Select(x=>new Student() { ID = x.ID,Score = x.Score,Name = x.Name }).ToList();
			list.Add(student);
			await SaveStudents(list);
			bindingStudents.Add(student);
			return student.ID;
		}

		private async void btnAdd_Click(object sender, EventArgs e)
		{
			try
			{
				if (!loaded)
				{
					throw new Exception("请先加载");
				}
				if (tboxName.Text.Length == 0 || tboxScore.Text.Length == 0)
				{
					throw new ArgumentException("缺少必填内容");
				}
				if (!Regex.IsMatch(tboxName.Text, REG_NAME))
				{
					throw new FormatException("姓名不符合规范");
				}
				if (!int.TryParse(tboxScore.Text, out var v) || v < 0 || v > 100)
				{
					throw new FormatException("请输入有效整数值，范围：0-100");
				}
				Student student = new Student();
				student.Name = tboxName.Text;
				student.Score = int.Parse(tboxScore.Text);
				int id = await AddStudent(student);
				BeginInvoke(() =>
				{
					dgvStudents.FirstDisplayedScrollingRowIndex = dgvStudents.Rows.Count - 1;
				});
				MessageBox.Show("添加成功", "提示");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "错误");
			}

		}

		private async void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dgvStudents.SelectedRows.Count > 0)
			{
				if (MessageBox.Show($"确定删除这{dgvStudents.SelectedRows.Count}条学生信息？","警告",MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					((ToolStripMenuItem)sender).Enabled = false;
					try
					{
						var toDelete = dgvStudents.SelectedRows.Cast<DataGridViewRow>().Where(x => x.DataBoundItem != null).Select(x => (Student)x.DataBoundItem).ToList();
						var list = bindingStudents.ToList();
						foreach (var item in toDelete)
						{
							list.Remove(item);
						}
						await SaveStudents(list);
						foreach (var item in toDelete)
						{
							bindingStudents.Remove(item);
						}
						MessageBox.Show("删除成功","提示");
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
					}
					finally
					{
						((ToolStripMenuItem)sender).Enabled = true;
					}

				}
			}
		}

		private async void 编辑ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dgvStudents.SelectedRows.Count > 1)
			{
				MessageBox.Show("不支持批量修改","提示");
			}
			else if(dgvStudents.SelectedRows.Count == 1)
			{
				DataGridViewRow row = dgvStudents.SelectedRows[0];
				if (row.DataBoundItem != null)
				{
					((ToolStripMenuItem)sender).Enabled = false;
					EditForm editForm = new EditForm((Student)row.DataBoundItem);
					try
					{
						if (editForm.ShowDialog() == DialogResult.OK)
						{
							var list = bindingStudents.Select(x=>new Student() { ID=x.ID,Name=x.Name,Score=x.Score}).ToList();
							var target = list.FirstOrDefault(x => x.ID == editForm.Result.ID);
							if (target != null)
							{
								target.Score = editForm.Result.Score;
							}
							else
							{
								MessageBox.Show($"ID：{editForm.Result.ID}的学生不存在", "错误");
								return;
							}
							await SaveStudents(list);
							var targetView = bindingStudents.FirstOrDefault(x => x.ID == editForm.Result.ID);
							if (targetView != null)
							{
								targetView.Score = editForm.Result.Score;
							}
							MessageBox.Show("更新成功", "提示");
						}
					}
					catch(Exception ex)
					{
						MessageBox.Show(ex.Message, "错误");
					}
					finally
					{
						editForm.Dispose();
						((ToolStripMenuItem)sender).Enabled = true;
					}
				}

			}
		}
	}
	public class Student
	{
		public int ID {  get; set; }
		public string Name { get; set; }
		public int Score { get; set; }
		
	}
}
