using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using (var db = new AppDbContext())
        {
            db.Sales.Add(new Sale
            {
                ProductName = "Tablet",
                Price = 500
            });
            db.SaveChanges();
            int count = db.Sales.Count();
            Console.WriteLine($"Команди виконано успішно, загальна кількість продажів: {count}");
        }
    }
}

