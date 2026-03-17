using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    public class StudentManagement
    {
        private List<Student> students = new List<Student>();

        // 添加学生
        public bool AddStudent(Student student)
        {
            if (student == null)
                return false;

            // 学号不能重复
            if (students.Any(s => s.Id == student.Id))
                return false;

            students.Add(student);
            return true;
        }

        // 删除学生
        public bool DeleteStudent(string id)
        {
            Student stu = students.FirstOrDefault(s => s.Id == id);
            if (stu == null)
                return false;

            students.Remove(stu);
            return true;
        }

        // 修改学生
        public bool UpdateStudent(Student student)
        {
            if (student == null)
                return false;

            Student oldStudent = students.FirstOrDefault(s => s.Id == student.Id);
            if (oldStudent == null)
                return false;

            oldStudent.Name = student.Name;
            oldStudent.Gender = student.Gender;
            oldStudent.Age = student.Age;
            oldStudent.Pic = student.Pic;

            return true;
        }

        // 按学号精确查询
        public Student FindStudentById(string id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        // 按学号或姓名模糊查询
        public List<Student> FindStudents(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Student>();

            keyword = keyword.Trim();

            return students
                .Where(s => s.Id.Contains(keyword) || s.Name.Contains(keyword))
                .ToList();
        }

        // 获取全部学生
        public List<Student> GetAllStudents()
        {
            return students;
        }
    }
}