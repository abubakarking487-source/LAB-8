using System;

class Program
{
    static void Main()
    {
        // Lab 8: Books Catalogue & Cart Prototype

        string bookTitle = "The Alchemist";
        decimal bookPrice = 1800m;
        int availableStock = 5;
        int quantity = 2;

        Console.WriteLine("BOOKS CATALOGUE");
        Console.WriteLine("------------------------------");
        Console.WriteLine("Book: " + bookTitle);
        Console.WriteLine("Price: PKR " + bookPrice);
        Console.WriteLine("Available copies: " + availableStock);
        Console.WriteLine("Requested quantity: " + quantity);

        if (quantity > 0 && quantity <= availableStock)
        {
            decimal cartTotal = bookPrice * quantity;

            Console.WriteLine("\nCart total: PKR " + cartTotal);
            Console.WriteLine("Order can be placed.");

            // Reduce stock after successful order confirmation.
            availableStock -= quantity;
            Console.WriteLine("Remaining stock: " + availableStock);
        }
        else
        {
            Console.WriteLine("\nInvalid quantity or insufficient stock.");
        }
    }
}
