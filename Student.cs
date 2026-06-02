using OOPs_CSharp.Interfaces;

namespace OOPs_CSharp.Models
{
    public class Student : Person, IDisplay
    {
        public string Course { get; set; }

        public void Display()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Course: {Course}");
        }
    }
}