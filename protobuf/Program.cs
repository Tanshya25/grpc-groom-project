using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Course.Protobuf.Test;

Console.WriteLine("Welcome to Protobuf test!");
var emp=new Employee();
emp.FirstName="John";
emp.LastName="Doe";
emp.IsRetired=false;
var birthdate=new DateTime(1990,1,1);
birthdate=DateTime.SpecifyKind(birthdate,DateTimeKind.Utc);
emp.BirthDate=Timestamp.FromDateTime(birthdate);
emp.Age=32;
emp.MaritalStatus=Employee.Types.MaritalStatus.Married;
emp.PreviousEmployers.Add("Microsoft");
emp.PreviousEmployers.Add("Google");
emp.CurrentAddress = new Address();
emp.CurrentAddress.City="India";
emp.CurrentAddress.StreetName="xyz";
emp.CurrentAddress.HouseNumber=29;
emp.Relatives.Add("Brother","Jack");
emp.Relatives.Add("Sister","Jill");
emp.Relatives.Add("Father","James");

using (var output=File.Create("emp.dat"))
{
    emp.WriteTo(output);
}

Employee empFromFile;
using (var input = File.OpenRead("emp.dat"))
{
    empFromFile=Employee.Parser.ParseFrom(input);
}

Console.WriteLine("Protobuf test complete :-)");

// dotnet add package Google.Protobuf    dotnet add package Grpc.Tools


//improved stream handling
