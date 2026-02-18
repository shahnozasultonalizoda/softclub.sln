using Domain.Models;

namespace Infrastructure.Helpers;

public class StudentService
{
    private List<Student> students = [];
    public List<Student> GetStudents()
    {
        return students;
    }
    public void AddStudent(Student student)
    {
        students.Add(student);
    }

    public void UpdateStudent(Student student)
    {
        foreach(var item in students)
        {
            if (item.Id == student.Id)
            {
                item.Lastname = student.Lastname;
                item.BirthDate = student.BirthDate;
                item.Address = student.Address;
                return;
            }
        }
    }

    public void Delete(int id)
    {
        foreach(var item in students)
        {
            if (item.Id == id)
            {
                students.Remove(item);
                return;
            }
        }
    }
}
