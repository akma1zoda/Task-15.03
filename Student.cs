using System;

namespace LS_3;

public class Student
{
    public int Id;
    public string Name;
    public int Age;
    public double Average;
    public Student(int id, string name, int age, double avarage)
    {
        Id = id;
        Name = name;
        Age = age;
        Average = avarage;
    }
    public void GetInfo()
    {
        System.Console.WriteLine($"Id={Id}");
        System.Console.WriteLine($"Name: {Name}");
        System.Console.WriteLine($"Age: {Age}");
        System.Console.WriteLine($"Average Grade: {Average}");
    }
    public bool IsExcellentStudent()
    {
        if(Average > 4.0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
