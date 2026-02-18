using Domain.Models;

namespace Infrastructure.Services;

public class TeacherService
{
    private List<Teacher> Teachers = [];

    public List<Teacher> GetTeachers()
    {
        return Teachers;
    }
    public void AddTeacher(Teacher teacher)
    {
        Teachers.Add(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        foreach(var item in Teachers)
        {
            if (item.Id == teacher.Id)
            {
                item.Firstname = teacher.Firstname;
                item.Lastname = teacher.Lastname;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
                return;
            }
        }
    }

    public void Delete(int id)
    {
        foreach(var item in Teachers)
        {
            if (item.Id == id)
            {
                Teachers.Remove(item);
                return;
            }
        }
    }
}
