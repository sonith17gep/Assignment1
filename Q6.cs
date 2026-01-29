using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment1
{
    class MyClass
    {
        protected string myString= " string ";
        public string ContainedString
        {
            set { myString = value; }
        }
        public virtual string GetString()
        {
            return myString;
        }
    }
    class MyDerivedClass : MyClass
    {
        public override string GetString()
        {
            string result = base.GetString()+"(output from derived class)";
            return result;
        }
    }
    internal class Q6
    {
        static void Main(string[] args)
        {
            MyDerivedClass obj = new MyDerivedClass();
            Console.WriteLine(obj.GetString());
        }
    }
}
