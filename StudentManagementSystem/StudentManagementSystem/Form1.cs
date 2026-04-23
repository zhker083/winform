using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// 学生管理主窗体：负责与用户交互，并调用 StudentManagement 完成数据操作。
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// 学生数据管理对象。
        /// 在 Load 中初始化，避免构造阶段异常直接导致窗体创建失败。
        /// </summary>
        private StudentManagement manager;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 窗体加载事件：初始化管理器、初始化控件状态、绑定事件、首次刷新表格。
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1) 初始化数据管理器（捕获异常，防止启动崩溃）。
            try
            {
                manager = new StudentManagement();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Enabled = false;
                return;
            }

            // 2) 初始化年龄下拉框（1~100）。
            for (int i = 1; i <= 100; i++) cmbAge.Items.Add(i);

            // 3) 默认进入“添加模式”。
            rbControlAdd.Checked = true;

            // 4) 补充事件绑定（部分事件未在 Designer 中绑定）。
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnFind.Click += btnFind_Click;
            btnShowAll.Click += btnShowAll_Click;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
            rbControlAdd.CheckedChanged += ModeRadioChanged;
            rbControlUpdate.CheckedChanged += ModeRadioChanged;

            // 5) 设置表格行高，方便图片列展示。
            dgvStudents.RowTemplate.Height = 80;

            // 6) 首次加载表格数据。
            RefreshGrid();
        }

        /// <summary>
        /// 上传照片：从磁盘选择图片，显示到 PictureBox；
        /// 若当前处于修改模式且有选中行，同时同步更新该行图片列显示。
        /// </summary>
        private void btnChoosePic_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    picStudent.Image = Image.FromFile(ofd.FileName);

                    // 修改模式下，直接更新当前选中行图片单元格，提升交互即时性。
                    if (rbControlUpdate.Checked && dgvStudents.SelectedRows.Count > 0)
                    {
                        var selectedRow = dgvStudents.SelectedRows[0];
                        selectedRow.Cells[4].Value = (Image)picStudent.Image.Clone();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"加载图片失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 模式切换事件：
        /// - 添加模式：允许编辑学号、启用添加按钮；
        /// - 修改模式：锁定学号、启用修改按钮，并从表格回显当前选中学号。
        /// </summary>
        private void ModeRadioChanged(object sender, EventArgs e)
        {
            bool isAdd = rbControlAdd.Checked;
            txtId.Enabled = isAdd;
            btnAdd.Enabled = isAdd;
            btnUpdate.Enabled = !isAdd;

            if (!isAdd)
            {
                if (dgvStudents.SelectedRows.Count > 0)
                {
                    var id = dgvStudents.SelectedRows[0].Cells[0].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(id)) txtId.Text = id;
                }
            }
            else
            {
                txtId.Text = string.Empty;
            }
        }

        /// <summary>
        /// 校验输入：学号、姓名、性别、年龄均为必填。
        /// </summary>
        private bool ValidateInputs(out string id, out string name, out string gender, out int age)
        {
            id = txtId.Text?.Trim();
            name = txtName.Text?.Trim();
            gender = rbMale.Checked ? "男" : (rbFemale.Checked ? "女" : null);
            age = -1;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("学号不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("姓名不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (gender == null)
            {
                MessageBox.Show("请选择性别", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbAge.SelectedItem == null || !int.TryParse(cmbAge.SelectedItem.ToString(), out age))
            {
                MessageBox.Show("请选择年龄", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 清空输入控件，回到“待录入”状态。
        /// </summary>
        private void ClearInputs()
        {
            txtId.Text = string.Empty;
            txtName.Text = string.Empty;
            rbMale.Checked = true;
            cmbAge.SelectedIndex = -1;
        }

        /// <summary>
        /// 刷新 DataGridView。
        /// - list 为空：展示全部学生；
        /// - list 不为空：展示指定查询结果。
        /// </summary>
        private void RefreshGrid(IEnumerable<Student> list = null)
        {
            dgvStudents.Rows.Clear();
            var students = list == null ? manager.GetAllStudents() : list.ToList();

            foreach (var s in students)
            {
                dgvStudents.Rows.Add(s.Id, s.Name, s.Gender, s.Age.ToString(), s.Picture);
            }
        }

        /// <summary>
        /// 添加按钮：校验输入 -> 组装 Student -> 调用 Add -> 刷新与清空。
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string id, out string name, out string gender, out int age)) return;

            var student = new Student
            {
                Id = id,
                Name = name,
                Gender = gender,
                Age = age,
                Picture = picStudent.Image
            };

            if (!manager.AddStudent(student))
            {
                MessageBox.Show("添加失败，学号可能已存在。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshGrid();
            ClearInputs();
        }

        /// <summary>
        /// 修改按钮：以学号定位记录并更新其他字段。
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var id = txtId.Text?.Trim();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("请输入要修改的学号", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out string vid, out string name, out string gender, out int age)) return;

            var student = new Student
            {
                Id = id,
                Name = name,
                Gender = gender,
                Age = age,
                Picture = picStudent.Image
            };

            if (!manager.UpdateStudent(student))
            {
                MessageBox.Show("修改失败，未找到该学号。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshGrid();
            ClearInputs();
        }

        /// <summary>
        /// 删除按钮：优先使用表格选中行学号，其次使用输入框学号。
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string id = null;
            if (dgvStudents.SelectedRows.Count > 0)
            {
                id = dgvStudents.SelectedRows[0].Cells[0].Value?.ToString();
            }
            if (string.IsNullOrWhiteSpace(id)) id = txtId.Text?.Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("请选择或输入要删除的学号", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!manager.DeleteStudent(id))
            {
                MessageBox.Show("删除失败，未找到该学号。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshGrid();
            ClearInputs();
        }

        /// <summary>
        /// 查询按钮：按学号/姓名关键字模糊查询并展示结果。
        /// </summary>
        private void btnFind_Click(object sender, EventArgs e)
        {
            var keyword = txtFind.Text?.Trim();
            var results = manager.FindStudents(keyword);
            RefreshGrid(results);
        }

        /// <summary>
        /// 显示全部按钮：恢复全量列表。
        /// </summary>
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        /// <summary>
        /// 表格选中行变化：在修改模式下，把选中学生信息回显到左侧输入区。
        /// </summary>
        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0) return;

            var row = dgvStudents.SelectedRows[0];
            var id = row.Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(id)) return;

            var student = manager.FindStudentById(id);
            if (student == null) return;

            if (rbControlUpdate.Checked)
            {
                txtId.Text = student.Id;
                txtName.Text = student.Name;
                if (student.Gender == "男") rbMale.Checked = true; else rbFemale.Checked = true;
                cmbAge.SelectedItem = student.Age;
                picStudent.Image = student.Picture;
            }
        }
    }
}
