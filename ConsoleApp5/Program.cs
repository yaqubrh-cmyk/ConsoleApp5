namespace ConsoleApp4
{
    public class program




    {
        static void Main()
        {



            //Student student = new Student();
            //student.Name = "Milan";
            //student.Age = 21;

            //Console.WriteLine($"Name: {student.Name}, Age: {student.Age}");
            //    }
            //    }
            //}




            //            BankAccount bankAccount = new BankAccount();
            //            {
            //                bankAccount.GETBalance();

            //                Console.WriteLine($"Balance: {bankAccount.GETBalance()}");
            //            }
            //        }
            //    }

            Console.WriteLine("MENU");
            Console.WriteLine("--------------");
            Console.WriteLine("1Add,2subtract,3myltiply");
            Console.WriteLine("regemleri secin:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int secim = int.Parse(Console.ReadLine());

            if (secim == 1)
                Console.WriteLine($"{a}+{b}={a + b}");
            else if (secim == 2)
                Console.WriteLine($"{a}-{b}={a - b}");

            else if (secim == 3)
                Console.WriteLine($"{a}*{b}={a * b}");



        }
    }
}
