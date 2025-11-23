using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeProject
{
    class First
    {
     public void Display()
        {
            Console.WriteLine("this class is parent class");
        }
    }
    class Pareant : First
    {
       public void Show()
        {
            Console.WriteLine("this class is child class");
        }
    }
    class Child:Pareant { }
    class Programm
    {
     public   static void Main()
        {
            Child obj = new Child();
           // obj.Display();  // Inherited from Parent
            obj.Show();     // Defined in Child


        }
    }

}
