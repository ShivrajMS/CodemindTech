using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CodemindTech
{
    class Company
    {

        public const String CompanyName = "CodeMindTech";
        public const double PI = 3.14;

        public readonly int EmployeeId;
        public readonly DateTime CreatedDate;


        public Company(int id)
        {

            EmployeeId = id;
            CreatedDate = DateTime.Now;


        }

        public void display()
        {
            Console.WriteLine("Company name" + CompanyName);
            Console.WriteLine("PI value" + PI);
            Console.WriteLine("EmployeeID" + EmployeeId);
            Console.WriteLine("Created Date" + CreatedDate);
        }


       







    }



}

