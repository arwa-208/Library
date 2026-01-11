namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //phase1: system storage

            string[] titles = new string[100];
            string[] authors = new string[100];
            string[] ISBN = new string[100];
            bool[] availability = new bool[100];
            string[] Borrower = new string[100];

            int LastBookIndex = -1;

            //seed data:

            titles[0] = "Engineering Rule";
            authors[0] = "Sam Leo";
            ISBN[0] = "A5478";
            Borrower[0] = "Mark Steven";
            LastBookIndex++;


            titles[1] = "Marketing";
            authors[1] = "Ali jehad";
            ISBN[1] = "K4509";
            Borrower[1] = "";
            LastBookIndex++;

            //phase2

            bool exit = false;
            while (true)
            {

                Console.WriteLine("Welcome to the library System");
                Console.WriteLine("1. Add new book");
                Console.WriteLine("2. Borrow book");
                Console.WriteLine("3. Return book");
                Console.WriteLine("4. Search book");
                Console.WriteLine("5. List available book");
                Console.WriteLine("6. Transfer book");
                Console.WriteLine("7. Exit");
                Console.WriteLine("Select an option");
                int option = int.Parse(Console.ReadLine());

                switch (option)
                {

             case1:
                

                Console.WriteLine("Enter book title");
                titles[LastBookIndex + 1] = Console.ReadLine();

                Console.Write("Enter author name: ");
                authors[LastBookIndex + 1] = Console.ReadLine();

                Console.WriteLine("Enter ISBN");
                ISBN[LastBookIndex + 1] = Console.ReadLine();

                availability[LastBookIndex] = true;
                Borrower[LastBookIndex] = "";

                //output:

                Console.WriteLine("Book added successfully!!");
                break;





                







            }















        }





























    }

   
}
  


