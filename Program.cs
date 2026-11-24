
using System.Text;
using ConsoleApp18;

Console.OutputEncoding = Encoding.UTF8;

Console.Write("neçə tələbə yaratmaq istəyirsiniz?: ");
int studentCount = int.Parse(Console.ReadLine());
Console.Write("neçə Müəllim yaratmaq istəyirsiniz?: ");
int teacherCount = int.Parse(Console.ReadLine());
Student[] students = new Student[studentCount];
Teacher[] teachers = new Teacher[teacherCount];
int validStudentCount = 0;
for (int i = 0; i < studentCount; i++)
{
    Student student = new Student();


    if (student.isValid == true)

    {

        students[validStudentCount] = student;
        validStudentCount++;
    }

}
Array.Resize(ref students, validStudentCount);
int validTeacherCount = 0;
for (int i = 0; i < teacherCount; i++)
{
    Teacher teacher = new Teacher();
    if (teacher.isValid == true)
    {
        teachers[validTeacherCount] = teacher;
        validTeacherCount++;
    }
}
Array.Resize(ref teachers, validTeacherCount);

foreach (Student student in students)
{
    student.DisplayInfo();
}
foreach (Teacher teacher in teachers)
{
    teacher.DisplayInfo();
}