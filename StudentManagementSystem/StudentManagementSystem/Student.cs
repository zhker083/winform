using System.Drawing;

namespace StudentManagementSystem
{
    /// <summary>
    /// 学生实体：用于在界面层和管理层之间传递学生信息。
    /// </summary>
    public class Student
    {
        /// <summary>
        /// 学号（唯一标识）。
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 姓名。
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 性别（当前使用“男/女”字符串）。
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 年龄。
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// 学生照片。
        /// 由界面层通过 PictureBox 赋值，用于在 DataGridView 图片列中显示。
        /// </summary>
        public Image Picture { get; set; }
    }
}