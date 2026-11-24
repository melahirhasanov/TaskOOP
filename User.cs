namespace ConsoleApp18
{
    public abstract class User

    {

        public int countizm = 0;
        public int Id { get; private set; }
        public string Name { get { return field; } set { if (!string.IsNullOrWhiteSpace(value) && value.Length > 3) { field = value; } else { Console.Write("Adi duz daxil etmemisiniz\n"); countizm++; } } }

        public string Email { get { return field; } set { if ((value.Trim().EndsWith(".com")) && value.Contains("@") && !string.IsNullOrWhiteSpace(value)) { field = value; } else { Console.Write("Emaili duz daxil etmemisiniz \n"); countizm++; } } }

        public string Password { get { return field; } set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 8 && value.Any(char.IsUpper) && value.Any(char.IsLower) && value.Any(c => !char.IsLetterOrDigit(c)) && value.Any(char.IsDigit)) { field = value; } else { Console.Write("Parolunuz guclu hesab edilmir duz daxil etmemisiniz\n"); countizm++; } } }

        public int Age { get { return field; } set { if (value > 18) { field = value; } else { Console.WriteLine("yasiniz qeydiyyata catmir\n"); countizm++; } } }

        static int count;

        public bool isValid { get; private set; }

        public User()
        {
            this.Id = count;
            Console.Write("Name: ");
            Name = Console.ReadLine();

            Console.Write("Email: ");
            Email = Console.ReadLine();

            Console.Write("Password: ");
            Password = Console.ReadLine();

            Console.Write("Age: ");
            Age = int.TryParse(Console.ReadLine(), out int age) ? age : 0;
            count++;
            isValid = countizm == 0;
        }


        public abstract void ShowRole();
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Email: {Email}");
        }





    }
}
