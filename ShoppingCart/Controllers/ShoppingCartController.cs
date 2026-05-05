using Microsoft.AspNetCore.Mvc;

namespace ShoppingCart.Controllers;

[ApiController]
[Route("cart")]
public class ShoppingCartController : ControllerBase
{
    private static ShoppingCart cart = new ShoppingCart(1);

    [HttpGet]
    public object GetCart()
    {
        return new
        {
            cart.UserID,
            cart.Items,
            Total = cart.GetTotalPrice()
        };
    }

    [HttpPost]
    public string CreateCart()
    {
        cart = new ShoppingCart(1);
        return "Cart created";
    }

    [HttpPut("add/{id}")]
    public string AddProduct(int id)
    {
        if (id == 1)
        {
            cart.AddProduct(new Product(1, "keyboard", 300), 1);
        }
        else if (id == 2)
        {
            cart.AddProduct(new Product(2, "mouse", 100), 1);
        }
        else if (id == 3)
        {
            cart.AddProduct(new Product(3, "headset", 400), 1);
        }
        else if (id == 4)
        {
            cart.AddProduct(new Product(4, "laptop", 1000), 1);
        }

        return "Product added";
    
    }

    [HttpDelete("{id}")]
    public string DeleteProduct(int id)
    {
        cart.RemoveProduct(id);
        return "Product removed";
    }
}