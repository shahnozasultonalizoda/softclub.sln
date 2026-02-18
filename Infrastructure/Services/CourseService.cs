using System.Data;
using Domain.Models;

namespace Infrastructure.Services;

public class CourseService
{
    private List<Course> Courses = [];
    public List<Course> GetCourses()
    {
        return Courses;
    }
    public void AddCourses(Course course)
    {
        Courses.Add(course);
    }

    public void UpdateStudent(Course course)
    {
        foreach(var item in Courses)
        {
            if (item.Id == course.Id)
            {
                item.Title=course.Title;
                item.Description=course.Description;
                item.Fee=course.Fee;
                item.HasDiscount=course.HasDiscount;
                return;
            }
        }
    }

    public void Delete(int id)
    {
        foreach(var item in Courses)
        {
            if (item.Id == id)
            {
                Courses.Remove(item);
            }
        }
    }
}
