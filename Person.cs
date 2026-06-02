namespace OOPs_CSharp.Models
{
    public class Person
    {
        private string name = "";

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age { get; set; }

        public string Email { get; set; } = "";
    }
}