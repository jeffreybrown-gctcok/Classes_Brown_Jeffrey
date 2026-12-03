using System;
using System.Collections.Generic;
using System.Text;

namespace Classes_Brown_Jeffrey
{
    internal class Greetings
    {
        //create public method does not need a return
        public void Welcome()
        {
            //write message
          Console.WriteLine("Welcome to my project");
        }
        //make hello function
        public void Hello(string name)
        {
            Console.WriteLine($"{name}, thank you for joining us today!");
        }
    }
}
