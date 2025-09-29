using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SimpleProjectDomain
{
    public class Person
    {
      public int Id { get;private set; } //primary key
      public string FirstName { get;private set; }
      public string LastName { get; private set; }
      public  DateTime DateOfBirth { get; private set; }
      public List<Task> Tasks { get; private set; }=new List<Task>();
        public Person()
        {
        }
        public Person( string firstName, string lastName, DateTime dateOfBirth)
        { 
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        }  
    }
}
