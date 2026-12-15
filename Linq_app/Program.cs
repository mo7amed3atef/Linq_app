using Linq_app.Data;
using Microsoft.EntityFrameworkCore;

namespace Linq_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            // 1-List all customers' first and last names along with their email addresses.
            var customers = _context.Customers.Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });

            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.FirstName} {customer.LastName} - {customer.Email}");
            }

            // 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var orders = _context.Orders.Where(o => o.StaffId == 3);

            foreach (var order in orders)
            {
                Console.WriteLine($"{order.OrderId} - {order.StaffId}");
            }

            // 3- Get all products that belong to a category named "Mountain Bikes".
            var products = _context.Products.Where(p => p.Category.Name == "Mountain Bikes");

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductId} - {product.Name}");
            }

            // 4-Count the total number of orders per store.
            var orders = _context.Orders.GroupBy(o => o.StoreId).Select(o => new
            {
                o.Key,
                Count = o.Count()
            });

            foreach (var item in orders)
            {
                Console.WriteLine($"{item.Key} - {item.Count}");
            }

            // 5- List all orders that have not been shipped yet (shipped_date is null).
            var orders = _context.Orders.Where(o => o.ShippedDate == null);

            foreach (var order in orders)
            {
                Console.WriteLine(order.OrderId);
            }

            // 6- Display each customer’s full name and the number of orders they have placed.
            var customers = _context.Customers.Include(c => c.Orders).Select(c => new
            {
                FullName = c.FirstName + " " + c.LastName,
                OrdersCount = c.Orders.Count()
            });

            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.FullName} - {customer.OrdersCount}");
            }

            // 7- List all products that have never been ordered (not found in order_items). 
            var products = _context.Products.Where(p => !p.OrderItems.Any());

            foreach (var product in products)
            {
                Console.WriteLine(product.Name);
            }

            // 8- Display products that have a quantity of less than 5 in any store stock. 
            var products = _context.Stocks.Where(s => s.Quantity < 5).Select(s => s.Product);

            foreach (var product in products)
            {
                Console.WriteLine(product.Name);
            }

            // 9- Retrieve the first product from the products table.
            var firstProduct = _context.Products.FirstOrDefault();

            if (firstProduct != null)
            {
                Console.WriteLine(firstProduct.Name);
            }

            // 10- Retrieve all products from the products table with a certain model year. 
            var products = _context.Products.Where(p => p.ModelYear == 2020);

            foreach (var product in products)
            {
                Console.WriteLine(product.Name);
            }

            // 11- Display each product with the number of times it was ordered. 
            var products = _context.Products.Include(p => p.OrderItems).Select(p => new
            {
                p.Name,
                OrderCount = p.OrderItems.Count()
            });

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Name} - {product.OrderCount}");
            }

            // 12- Count the number of products in a specific category.
            var productsCount = _context.Products.Count(p => p.Category.Name == "Bikes");
            Console.WriteLine(productsCount);

            // 13- Calculate the average list price of products.
            var averageListPrice = _context.Products.Average(p => p.ListPrice);
            Console.WriteLine(averageListPrice);

            // 14- Retrieve a specific product from the products table by ID.
            var product = _context.Products.Find(1);

            if (product != null)
            {
                Console.WriteLine($"{product.ProductId} - {product.ProductName}");
            }

            // 15- List all products that were ordered with a quantity greater than 3 in any order.
            var products = _context.OrderItems.Where(o => o.Quantity > 3)
                .Join(
                    _context.Products,
                    o => o.ProductId,
                    p => p.ProductId,
                    (o, p) => new
                    {
                        p.ProductName,
                        o.Quantity
                    }
                );
            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.Quantity}");
            }

            // 16- Display each staff member’s name and how many orders they processed. 
            var staffOrders = _context.Staffs.Select(s => new
            {
                s.FirstName,
                s.LastName,
                OrderCount = s.Orders.Count()
            });

            foreach (var staff in staffOrders)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName} - {staff.OrderCount}");
            }

            // 17- List active staff members only (active = true) along with their phone numbers. 
            var activeStaff = _context.Staffs.Where(s => s.Active == true).Select(s => new
            {
                s.FirstName,
                s.LastName,
                s.Phone
            });

            foreach (var staff in activeStaff)
            {
                Console.WriteLine($"{staff.FirstName} {staff.LastName} - {staff.Phone}");
            }

            // 18- List all products with their brand name and category name. 
            var products = _context.Products
                .Select(p => new
                {
                    p.ProductName,
                    BrandName = p.Brand.Name,
                    CategoryName = p.Category.Name
                });

            foreach (var product in products)
            {
                Console.WriteLine($"Product: {product.ProductName}");
                Console.WriteLine($"Brand: {product.BrandName}");
                Console.WriteLine($"Category: {product.CategoryName}");
            }

            // 19- Retrieve orders that are completed. 
            var completedOrders = _context.Orders.Where(o => o.Status == "Completed");

            foreach (var order in completedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Status: {order.Status}");
            }

            // 20- List each product with the total quantity sold (sum of quantity from order_items).
            var products = _context.Products.Include(p => p.OrderItems).Select(p => new
            {
                p.ProductName,
                TotalQuantity = p.OrderItems.Sum(o => o.Quantity)
            });

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.TotalQuantity}");
            }

        }
    }
}
