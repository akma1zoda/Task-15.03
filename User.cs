using System;
using System.Security.Cryptography.X509Certificates;

namespace LS_3;

public class User
{
    public string FirstName;
    public string LastName;
    public string UserName;
    string password;

    public User(string firstName, string lastName, string userName, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        this.password = password;
    }
    public void GetInfo()
    {
        System.Console.WriteLine($"{FirstName} {LastName}");
    }
    public void Login(string userName, string password)
    {
        if(UserName == userName )
        {
            Console.WriteLine($"Login successful! Welcome, Mr./Ms. {FirstName} {LastName}");
        }
        else
        {
            Console.WriteLine("Login failed!");
        }
    }
}
