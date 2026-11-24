

namespace ConsoleApp18
{

    
        public class Student : User
        {

            public Student() : base() { }
            public override void ShowRole()
            {
                Console.WriteLine("I am Student");
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"name: {Name},age: {Age},email :{Email}");
            }
        }
    }

