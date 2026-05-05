namespace ShoppingCart;

public class ShoppingCart
{
    public int UserID { get; set; }
    public List<CartItem> Items { get; set; }

    public ShoppingCart(int userID)
    {
        UserID = userID;
        Items = new List<CartItem>();
    }

    public void AddProduct(Product product, int quantity)
    {
        bool found = false;
        foreach (var item in Items)
        {
            if (item.Product.Id == product.Id)
            {
                item.Quantity += quantity;
                found = true;
            }
        }

        if (!found)
        {
            Items.Add(new CartItem(product, quantity));
        }
    }

    public void RemoveProduct(int productID)
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i].Product.Id == productID)
            {
                Items.RemoveAt(i);
                break;
            }
        }
    }

    public double GetTotalPrice()
    {
        double total = 0;
        foreach (var item in Items)
        {
            total += item.Product.Price * item.Quantity;
        }

        return total;
    }

    public void PrintCart()
    {
        Console.WriteLine("User: " + UserID);
        foreach (var item in Items)
        {
            Console.WriteLine(item.Product.Name + " x " + item.Quantity);
        }

        Console.WriteLine("Total: " + GetTotalPrice());
        Console.WriteLine("--------------");
    }
}
