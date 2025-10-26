using TB3.ProductMiniProject.Database.AppDbContextModels;

using var context = new AppDbContext();
bool exit = false;

while (!exit)
{
    Console.WriteLine("\n📦 Product Management Menu");
    Console.WriteLine("1. Add Product");
    Console.WriteLine("2. View Products");
    Console.WriteLine("3. Update Product");
    Console.WriteLine("4. Delete Product");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddProduct(context);
            break;
        case "2":
            ViewProducts(context);
            break;
        case "3":
            UpdateProduct(context);
            break;
        case "4":
            DeleteProduct(context);
            break;
        case "5":
            exit = true;
            break;
        default:
            Console.WriteLine("❌ Invalid option.");
            break;
    }
}

static void AddProduct(AppDbContext context)
{
    Console.Write("Product Name: ");
    string name = Console.ReadLine();

    Console.Write("Price: ");
    decimal price = decimal.Parse(Console.ReadLine());

    Console.Write("Quantity: ");
    int quantity = int.Parse(Console.ReadLine());

    var product = new TblProduct
    {
        ProductName = name,
        Price = price,
        Quantity = quantity,
        CreatedDateTime = DateTime.Now
    };

    context.TblProducts.Add(product);
    context.SaveChanges();
    Console.WriteLine("✅ Product added.");
}

static void ViewProducts(AppDbContext context)
{
    var products = context.TblProducts.ToList();
    Console.WriteLine("\n📋 Product List:");
    foreach (var p in products)
    {
        Console.WriteLine($"{p.ProductId}: {p.ProductName} - {p.Price:C} ({p.Quantity} pcs)");
    }
}

static void UpdateProduct(AppDbContext context)
{
    Console.Write("Enter Product ID to update: ");
    int id = int.Parse(Console.ReadLine());

    var product = context.TblProducts.Find(id);
    if (product == null)
    {
        Console.WriteLine("❌ Product not found.");
        return;
    }

    Console.Write("New Name (leave blank to keep): ");
    string name = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(name)) product.ProductName = name;

    Console.Write("New Price (leave blank to keep): ");
    string priceInput = Console.ReadLine();
    if (decimal.TryParse(priceInput, out decimal price)) product.Price = price;

    Console.Write("New Quantity (leave blank to keep): ");
    string qtyInput = Console.ReadLine();
    if (int.TryParse(qtyInput, out int qty)) product.Quantity = qty;

    product.ModifiedDateTime = DateTime.Now;
    context.SaveChanges();
    Console.WriteLine("✅ Product updated.");
}

static void DeleteProduct(AppDbContext context)
{
    Console.Write("Enter Product ID to delete: ");
    int id = int.Parse(Console.ReadLine());

    var product = context.TblProducts.Find(id);
    if (product == null)
    {
        Console.WriteLine("❌ Product not found.");
        return;
    }

    context.TblProducts.Remove(product);
    context.SaveChanges();
    Console.WriteLine("🗑️ Product deleted.");
}