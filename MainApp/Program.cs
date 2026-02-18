using Domain.Models;
using Infrastructure.Services;
using Infrastructure.Helpers;

var stService = new StudentService();

var st1 = new Student
{
    Id = 1,
    Lastname = "shaha",
    BirthDate = new DateTime(2004 , 11, 12),
    Address = "krgkqne"
};

stService.AddStudent(st1);
foreach(var item in stService.GetStudents())
{
    System.Console.WriteLine($"{item.Id}\t{item.Lastname}\t{item.BirthDate}\t{item.Address}");
}