using System.Drawing;

namespace StudentManagementSystem
{
    public class Student
    {
        public string Id { get; set; }       // 学号
        public string Name { get; set; }     // 姓名
        public string Gender { get; set; }   // 性别
        public int Age { get; set; }         // 年龄
        public Image Pic { get; set; }       // 照片
    }
}