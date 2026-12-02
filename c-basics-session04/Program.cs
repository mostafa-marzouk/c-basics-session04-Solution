namespace c_basics_session04
{
    internal class Program
    {
        #region Q3
        //public static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //} 
        #endregion
        #region Q4
        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book title: " + title);
        //}
        #endregion
        #region Q5
        //static void AddBonusPages(int pages)
        //{
        //    int resulte= pages += 50;

        //    Console.WriteLine(resulte);
        //}
        #endregion
        #region Q6
        //static void ApplyDiscount(double[] prices)
        //{
        //    prices[0] -= 5;
        //    Console.WriteLine(prices[0]);
        //}
        #endregion
        #region Q7
        //static void AddBonusPages(ref int pages)
        //{
        //    int resulte = pages += 50;

        //    Console.WriteLine(resulte);
        //}
        #endregion
        #region Q8
        //static void ReplaceArray(ref double[] prices)
        //{
        //    double[] newPrices = { 10.0, 12.5, 15.0 };
        //    newPrices = prices;
        //    Console.WriteLine(newPrices[1]);


        //}
        #endregion
        #region Q9
        //static bool TryGetPrice(string title, out double price)
        //{
        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        Console.WriteLine($"title : {title} , preice : {price}");
        //        return true;
        //    }
        //    else
        //    {
        //        price = 0;
        //        Console.WriteLine($"title : {title} , preice : {price}");
        //        return false;
        //    }

        //}
        #endregion
        #region Q10

        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    if (pages == 300)
        //    {
        //        Console.WriteLine($"title : {title} ");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"title : {title} , preice : {pages}");

        //    }
        //}

        #endregion
        #region Q11
        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    if (pages == 300)
        //    {
        //        Console.WriteLine($"title : {title} ");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"title : {title} , preice : {pages}");

        //    }
        //}
        #endregion
        #region Q12

        //static void PrintAllTitles(params string[] titles)
        //{
        //    foreach (string title in titles)
        //    {
        //        Console.WriteLine(title);
            
        //    }

        //}

        #endregion


        static void Main(string[] args)
        {
            #region Q1
            /*
             Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
                the second price (index 1).
            */

            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion
            #region Q2
            /*
             Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
                shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.
             */
            //int[,] shelfCopies;
            //shelfCopies = new int[2, 2]
            //{ 
            //    {3 , 5 },
            //    {1 , 4 }
            //};
            //Console.WriteLine(shelfCopies[1,0]);

            #endregion
            #region Q3
            /*
             Write a method called PrintWelcomeMessage that takes no parameters and prints
                "Welcome to the Library!". Call it from Main.

             */
            //PrintWelcomeMessage();
            #endregion
            #region Q4
            /*
             Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
                "Clean Code".
             
             */
            //PrintBookTitle("Clean Code");
            #endregion
            #region Q5
            /*
             Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
                int pages = 400; and print pages afterward. What do you expect to see, and why?

             */
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);
            // because here we are make passing by value so the value of pages will not change in the main method it will remain 400
            #endregion
            #region Q6
            /*
             Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
                with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward. What do you expect to
                see, and why?
             */
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);
            // here we make passing by reference so the value of prices[0] will change in the main method it will become 20.5
            #endregion
            #region Q7
            /*
             Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
                 Call it and print pages afterward. How is the result different from question 5?
            */

            //int pages = 400;
            //AddBonusPages(ref pages);
            //Console.WriteLine(pages);
            // we use ref keyword to pass the variable by reference so the value of pages will change in the main method it will become 450
            #endregion
            #region Q8
            /*
             Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
                new array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Length
                  afterward.
             */
            //double[] prices = { 25.5, 40.0, 33.75 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices[1]);

            #endregion
            #region Q9
            /*
             Write a method bool TryGetPrice(string title, out double price) that returns true and sets
                price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0. Call it 
            */
            //double price = default;
            //string title = "Clean Code";

            //TryGetPrice(title, out price);
            #endregion
            #region Q10
            /*
             Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
                it once with only a title, and once passing both a title and pages.

             */

            //string title = "Clean Code";
            //int pages = 300;
            //PrintBookInfo(title, pages);
            #endregion
            #region Q11
            /*
             Using the PrintBookInfo method from the question above, call it by naming the
                parameters, passing pages before title
             
             */
            //string title = "Clean Code";
            //int pages = 300;
            //PrintBookInfo(pages: pages, title: title);
            #endregion
            #region Q12
            /*
             Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
                Call it with three book titles

             */

            //PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Design Patterns");
            #endregion

        }
    }
}
