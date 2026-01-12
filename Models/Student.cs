namespace StudentManagementWeb.Models
{
    public class Student
    {
        private static int _counter =1;

        public int Id { get; private set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Course { get; set; }

        public Student(string name, int age, string course)
        {
            Id = _counter++;
            Name = name;
            Age = age;
            Course = course;
        }
    }
}