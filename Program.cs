using System;

class Program
    {
static void Main()
    {
        Random random = new Random();
        int secretNumber = random.Next(1, 101);

        int guess = 0;
        int attempts = 0;

        Console.WriteLine("Mirese erdhe ne lojen time te vogel!!");
        Console.WriteLine("Numri qe kam menduar eshte midis 1 dhe 100.");
        Console.WriteLine("Provo ta gjesh ate!");

        while (guess != secretNumber)
        {
            Console.Write("Shkruaj nje numer: ");
            string userInput = Console.ReadLine();

            if (int.TryParse(userInput, out guess))
            {
                attempts++;

                if(guess < secretNumber)
                {
                    Console.WriteLine("Numri sekret eshte me i madh.Provo prap.");
                }

                else if(guess > secretNumber)
                {
                    Console.WriteLine("Numri sekret eshte me i vogel.Provo prap.");
                }

                else if(guess == secretNumber)
                {
                    Console.WriteLine($"Bravo, e gjetet numrin sekret, {secretNumber} pas {attempts} provash!");
                }

                else
                {
                    Console.WriteLine("Shkruaj nje numer te vlefshem!");
                }


            }
        }

    }

}



