

namespace ConsoleApp18
{
    internal class Teacher : User
    {
        public string Subject { get; private set; }
        public Teacher() : base()
        {
            Console.Write("Subject: ");
            Subject = Console.ReadLine();
        }

        public override void ShowRole()
        {
            Console.WriteLine($"I am a Teacher. My subject is {Subject}");
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"name: {Name},age: {Age},email :{Email},Subjeect: {Subject}");
        }
    }
}