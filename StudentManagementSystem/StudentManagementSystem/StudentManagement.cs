using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    /// <summary>
    /// 学生数据管理类。
    /// 当前为内存存储实现（使用 List 保存数据）。
    /// </summary>
    public class StudentManagement
    {
        /// <summary>
        /// 内存中的学生集合。
        /// </summary>
        private List<Student> students = new List<Student>();

        /// <summary>
        /// 添加学生。
        /// </summary>
        /// <param name="student">待添加的学生对象。</param>
        /// <returns>
        /// true：添加成功；
        /// false：参数为空或学号重复。
        /// </returns>
        public bool AddStudent(Student student)
        {
            // 参数校验：不允许空对象。
            if (student == null)
                return false;

            // 业务规则：学号必须唯一。
            if (students.Any(s => s.Id == student.Id))
                return false;

            students.Add(student);
            return true;
        }

        /// <summary>
        /// 删除学生。
        /// </summary>
        /// <param name="id">学号。</param>
        /// <returns>true：删除成功；false：未找到对应学号。</returns>
        public bool DeleteStudent(string id)
        {
            // 在集合中查找目标学生。
            Student stu = students.FirstOrDefault(s => s.Id == id);
            if (stu == null)
                return false;

            students.Remove(stu);
            return true;
        }

        /// <summary>
        /// 修改学生信息（按学号定位）。
        /// </summary>
        /// <param name="student">包含新数据的学生对象。</param>
        /// <returns>true：修改成功；false：参数为空或未找到目标学号。</returns>
        public bool UpdateStudent(Student student)
        {
            if (student == null)
                return false;

            // 根据学号查找原记录。
            Student oldStudent = students.FirstOrDefault(s => s.Id == student.Id);
            if (oldStudent == null)
                return false;

            // 覆盖可修改字段。
            oldStudent.Name = student.Name;
            oldStudent.Gender = student.Gender;
            oldStudent.Age = student.Age;
            oldStudent.Picture = student.Picture;
            return true;
        }

        /// <summary>
        /// 按学号精确查询。
        /// </summary>
        /// <param name="id">学号。</param>
        /// <returns>找到返回学生对象，否则返回 null。</returns>
        public Student FindStudentById(string id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        /// <summary>
        /// 按学号或姓名进行模糊查询。
        /// </summary>
        /// <param name="keyword">关键字。</param>
        /// <returns>匹配的学生列表；关键字为空时返回空列表。</returns>
        public List<Student> FindStudents(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Student>();

            keyword = keyword.Trim();

            return students
                .Where(s => s.Id.Contains(keyword) || s.Name.Contains(keyword))
                .ToList();
        }

        /// <summary>
        /// 获取全部学生。
        /// </summary>
        /// <returns>
        /// 返回集合副本，避免外部直接修改内部集合。
        /// </returns>
        public List<Student> GetAllStudents()
        {
            return new List<Student>(students);
        }
    }
}