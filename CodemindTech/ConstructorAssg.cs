using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{

    class student
    {
        int id;
        string name;

        //Default Constructor
        public student()
        {
            id= 0;
            name = "Not Assigned";
            Console.WriteLine("default constructor called");
        }

        //paramenterized Constructor
        public student( int i, string n)
        {
            id = i;
            name = n;
            Console.WriteLine("Parameterized Constructor called");
        }

        //Copy Constructor

        public student(student s)
        {
            id = s.id;
            name = s.name;
            Console.WriteLine("Copy Constructor Called");
        }

        public void display()
        {
            Console.WriteLine("ID:" +id);
            Console.WriteLine("Name:" + name);
            Console.WriteLine();
        }
    }


    internal class ConstructorAssg
    {
        static void Main()
        {
            //fro default constructor
            student s1 = new student();
            s1.display();

            //parameterized constructor
            student s2= new student(404, "Shivraj");
            s2.display();

            //copy constructor
            student s3 = new student(s2);
            s3.display();
        }
    }
}
