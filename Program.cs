using System.Reflection;

namespace assignment4
{
    internal class Program

    {
        static void Main(string[] args)
        {
            //question 1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            //question 2
            int[,] shelfcopies =
            {
                {3,5 }
                 , {1,4 }
            };
            Console.WriteLine(shelfcopies[1, 0]);
            //question 3
            printwelcomemassege();

            //question 4
            printbooktitle("clean code");
            //question 5
            int pages = 400;
            addbonuspages(pages);
            Console.WriteLine(pages);
            //question 6
            double[] discountprices = { 25.5, 40.0 };
            applaydiscount(discountprices);
            Console.WriteLine(discountprices[0]);
            //question 7
            int pagesbyref = 400;
            addbonuspagesbref(ref pagesbyref);
            //question 8
            replacearray(ref prices);
            Console.WriteLine(prices.Length);
            //question 9

            bool found = trygetprice("clean code", out double price);

            if (found)
            {
                Console.WriteLine(price);

            }
            //question 10
            printbookinfo("clean code");
            printbookinfo("clean code", 300);
            //question 11
            printbookinfo(pages: 300, title: "clean code");
            //question 12
            printalltitles("clean code", "c# basics", "asp.net");
            {
            }
            //question 3
            static void printwelcomemassege()
            {
                Console.WriteLine("welcome to the library");
            }
            //question 4

            static void printbooktitle(string title)
            {
                Console.WriteLine("booktitle" + title);
            }
            //question 5
            static void addbonuspages(int pages)
            {
                pages += 5;

            }
            //question 6
            static void applaydiscount(double[] prices)
            {
                prices[0] -= 5;
            }
            //question 7

            static void addbonuspagesbref(ref int pages)
            {
                pages += 50;
            }
            //question 8

            static void replacearray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }
            //question 9
            static bool trygetprice(string title, out double price)
            {
                if (title == "clean code")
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
            //question 10 and 11
            static void printbookinfo(string title, int pages = 300)
            {
                Console.WriteLine("book" + title + "pages" + pages);
            }

            //question 10 and 12

            static void printalltitles(params string[] titles)
            {
                foreach (string title in titles)
                {

                    Console.WriteLine(title);
                }

            }
        }

    }
}
    


               










                











            
















        
