using System;

class Program
{
    static Product[] products = new Product[100];
    static int productCount = 7;

    static int[] cartId = new int[10];
    static int[] cartQty = new int[10];
    static double[] cartTotal = new double[10];
    static int cartCount = 0;

    static string[] orderHistory = new string[100];
    static int orderCount = 0;
    static int receiptNo = 1;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        products[0] = new Product(101, "iPhone", "Apple", "Electronics", 10000, 5);
        products[1] = new Product(102, "Samsung S24", "Samsung", "Electronics", 8000, 20);
        products[2] = new Product(103, "Vivo Y27", "Vivo", "Electronics", 4000, 10);
        products[3] = new Product(201, "Smart Watch", "Xiaomi", "Accessories", 2500, 8);
        products[4] = new Product(202, "Smart Glasses", "RayBan", "Accessories", 5000, 6);
        products[5] = new Product(301, "Tesla", "Tesla", "Smart Cars", 2500000, 2);
        products[6] = new Product(302, "BYD", "BYD", "Smart Cars", 1800000, 3);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== SHOPPING CART SYSTEM ===");
            Console.WriteLine("1. View Products");
            Console.WriteLine("2. Search Product");
            Console.WriteLine("3. Filter Category");
            Console.WriteLine("4. Add to Cart");
            Console.WriteLine("5. View Cart");
            Console.WriteLine("6. Remove Item");
            Console.WriteLine("7. Update Quantity");
            Console.WriteLine("8. Clear Cart");
            Console.WriteLine("9. Checkout");
            Console.WriteLine("10. Order History");
            Console.WriteLine("11. Exit");
            Console.WriteLine("12. Add Product");
            Console.WriteLine("13. Delete Product");

            int choice = ReadInt("Enter choice: ");

            switch (choice)
            {
                case 1:
                    for (int i = 0; i < productCount; i++)
                        products[i].DisplayProduct();
                    break;

                case 2:
                    Console.Write("Keyword: ");
                    string keyword = (Console.ReadLine() ?? "").ToLower();

                    bool found = false;

                    for (int i = 0; i < productCount; i++)
                    {
                        if (products[i].Name.ToLower().Contains(keyword))
                        {
                            products[i].DisplayProduct();
                            found = true;
                        }
                    }

                    if (!found)
                        Console.WriteLine("No product found.");
                    break;

                case 3:
                    int cat = ReadInt("1 Electronics | 2 Accessories | 3 Smart Cars: ");

                    string selectedCat =
                        cat == 1 ? "Electronics" :
                        cat == 2 ? "Accessories" :
                        cat == 3 ? "Smart Cars" : "";

                    for (int i = 0; i < productCount; i++)
                        if (products[i].Category == selectedCat)
                            products[i].DisplayProduct();
                    break;

                case 4:
                {
                    int id = ReadInt("Enter ID: ");
                    Product? selected = FindProduct(id);

                    if (selected == null)
                    {
                        Console.WriteLine("Not found.");
                        break;
                    }

                    int qty = ReadInt("Quantity: ");

                    if (!selected.HasEnoughStock(qty))
                    {
                        Console.WriteLine("Not enough stock.");
                        break;
                    }

                    bool added = false;

                    for (int i = 0; i < cartCount; i++)
                    {
                        if (cartId[i] == id)
                        {
                            cartQty[i] += qty;
                            cartTotal[i] = selected.GetItemTotal(cartQty[i]);
                            added = true;
                        }
                    }

                    if (!added && cartCount < cartId.Length)
                    {
                        cartId[cartCount] = id;
                        cartQty[cartCount] = qty;
                        cartTotal[cartCount] = selected.GetItemTotal(qty);
                        cartCount++;
                    }

                    selected.DeductStock(qty);
                    Console.WriteLine("Added!");
                    break;
                }

                case 5:
                {
                    double total = 0;

                    for (int i = 0; i < cartCount; i++)
                    {
                        Product? p = FindProduct(cartId[i]);
                        if (p == null) continue;

                        Console.WriteLine($"{p.Name} x{cartQty[i]} = ₱{cartTotal[i]}");
                        total += cartTotal[i];
                    }

                    Console.WriteLine($"Total: ₱{total}");
                    break;
                }

                case 6:
                {
                    int rid = ReadInt("Enter ID: ");

                    for (int i = 0; i < cartCount; i++)
                    {
                        if (cartId[i] == rid)
                        {
                            Product? p = FindProduct(rid);
                            if (p != null)
                                p.AddStock(cartQty[i]);

                            for (int j = i; j < cartCount - 1; j++)
                            {
                                cartId[j] = cartId[j + 1];
                                cartQty[j] = cartQty[j + 1];
                                cartTotal[j] = cartTotal[j + 1];
                            }

                            cartCount--;
                            Console.WriteLine("Removed.");
                            break;
                        }
                    }
                    break;
                }

                case 7:
                {
                    int uid = ReadInt("Enter ID: ");
                    int newQty = ReadInt("New qty: ");

                    for (int i = 0; i < cartCount; i++)
                    {
                        if (cartId[i] == uid)
                        {
                            Product? p = FindProduct(uid);
                            if (p == null) break;

                            p.AddStock(cartQty[i]);

                            if (p.HasEnoughStock(newQty))
                            {
                                p.DeductStock(newQty);
                                cartQty[i] = newQty;
                                cartTotal[i] = p.GetItemTotal(newQty);
                                Console.WriteLine("Updated.");
                            }
                            break;
                        }
                    }
                    break;
                }

                case 8:
                    for (int i = 0; i < cartCount; i++)
                    {
                        Product? p = FindProduct(cartId[i]);
                        if (p != null)
                            p.AddStock(cartQty[i]);
                    }

                    cartCount = 0;
                    Console.WriteLine("Cart cleared.");
                    break;

                case 9:
                {
                    double grand = 0;

                    Console.WriteLine($"\nReceipt #{receiptNo:D4}");

                    for (int i = 0; i < cartCount; i++)
                    {
                        Product? p = FindProduct(cartId[i]);
                        if (p == null) continue;

                        double line = p.Price * cartQty[i];
                        Console.WriteLine($"{p.Name} x{cartQty[i]} = ₱{line}");
                        grand += line;
                    }

                    double discount = (grand >= 5000) ? grand * 0.10 : 0;
                    double final = grand - discount;

                    Console.WriteLine($"\nSubtotal: ₱{grand}");
                    Console.WriteLine($"Discount: ₱{discount}");
                    Console.WriteLine($"Final: ₱{final}");

                    orderHistory[orderCount++] =
                        $"Receipt #{receiptNo:D4} - ₱{final}";

                    receiptNo++;
                    cartCount = 0;
                    break;
                }

                case 10:
                    for (int i = 0; i < orderCount; i++)
                        Console.WriteLine(orderHistory[i]);
                    break;

                case 11:
                    running = false;
                    break;

                case 12:
                    if (productCount >= products.Length)
                    {
                        Console.WriteLine("Full list.");
                        break;
                    }

                    int nid = ReadInt("ID: ");
                    string name = ReadString("Name: ");
                    string brand = ReadString("Brand: ");
                    string catg = ReadString("Category: ");
                    double price = ReadDouble("Price: ");
                    int stock = ReadInt("Stock: ");

                    products[productCount] = new Product(nid, name, brand, catg, price, stock);
                    productCount++;

                    Console.WriteLine("Product added!");
                    break;

                case 13:
                    int did = ReadInt("Delete ID: ");
                    int index = -1;

                    for (int i = 0; i < productCount; i++)
                        if (products[i].Id == did)
                            index = i;

                    if (index == -1)
                    {
                        Console.WriteLine("Not found.");
                        break;
                    }

                    for (int i = index; i < productCount - 1; i++)
                        products[i] = products[i + 1];

                    productCount--;
                    Console.WriteLine("Deleted.");
                    break;
            }
        }
    }

    static Product? FindProduct(int id)
    {
        for (int i = 0; i < productCount; i++)
            if (products[i].Id == id)
                return products[i];

        return null;
    }

    static int ReadInt(string msg)
    {
        Console.Write(msg);

        int val;
        while (!int.TryParse(Console.ReadLine(), out val))
            Console.Write("Invalid. Try again: ");

        return val;
    }

    static double ReadDouble(string msg)
    {
        Console.Write(msg);

        double val;
        while (!double.TryParse(Console.ReadLine(), out val))
            Console.Write("Invalid. Try again: ");

        return val;
    }

    static string ReadString(string msg)
    {
        Console.Write(msg);
        return Console.ReadLine() ?? "";
    }
}