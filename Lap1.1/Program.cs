using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("C# Programming", 29.99m, 10, "John Doe");
            book.SellCopy();
            book.OrderCopies(5);
            Console.WriteLine(book.ToString());

            Magazine magazine = new Magazine("Tech Monthly", 5.99m, 20, 15, 42);
            magazine.SellCopy();
            magazine.AdjustQty(10);
            magazine.RecNewIssue();
            Console.ReadLine();
            Console.WriteLine(magazine.ToString());
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
