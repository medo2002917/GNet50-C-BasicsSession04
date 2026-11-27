namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01

            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            #endregion

            #region Question 02

            int[,] shelfCopies =
            {
            { 3, 5 },
            { 1, 4 }
        };

            Console.WriteLine(shelfCopies[1, 0]);

            #endregion

            #region Question 03

            PrintWelcomeMessage();

            #endregion

            #region Question 04

            PrintBookTitle("Clean Code");

            #endregion

            #region Question 05

            int pages = 400;

            AddBonusPages(pages);

            Console.WriteLine(pages); 

            #endregion

            #region Question 06

            prices = new double[] { 25.5, 40.0 };

            ApplyDiscount(prices);

            Console.WriteLine(prices[0]); 

            #endregion

            #region Question 07

            pages = 400;

            AddBonusPagesByRef(ref pages);

            Console.WriteLine(pages); 

            #endregion

            #region Question 08

            ReplaceArray(ref prices);

            Console.WriteLine(prices.Length); 

            #endregion

            #region Question 09

            double price;

            bool isFound = TryGetPrice("Clean Code", out price);

            if (isFound)
            {
                Console.WriteLine(price);
            }

            #endregion

            #region Question 10

            PrintBookInfo("Clean Code");

            PrintBookInfo("Code Complete", 500);

            #endregion

            #region Question 11

            PrintBookInfo(pages: 450, title: "Clean Code");

            #endregion

            #region Question 12

            PrintAllTitles("Clean Code", "Code Complete", "C# Basics");

            #endregion
        }
        #region Question 03 Method

        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        #endregion

        #region Question 04 Method

        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        #endregion

        #region Question 05 Method

        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        #endregion

        #region Question 06 Method

        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        #endregion

        #region Question 07 Method

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        #endregion

        #region Question 08 Method

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        #endregion

        #region Question 09 Method

        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }

        #endregion

        #region Question 10 Method

        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book title: " + title);
            Console.WriteLine("Pages: " + pages);
        }

        #endregion

        #region Question 12 Method

        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        #endregion
    }
}
