// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;

public class Item{
    int ProductId;
    int ProductName;
    int Price;

    public Item(int pid,int pn,int p){
        this.ProductId = pid;
        this.ProductName = pn;
        this.Price = p;
    }
}

public class Product : Item{
    int AvailableStock;
    public Product(int avs){
        this.AvailableStock = avs;
    }
}

public class CartItem : Item{
    int Quantity;
    int TotalPrice;

    public CartItem(int q,int t){
        this.Quantity = q;
        this.TotalPrice = t;
    }
}

public class ShoppingCart{
    List<Product> products = new List<Product>();
    List<CartItem> cartItems = new List<CartItem>();

    public void displayProducts(){
        for(int i = 0; i < products.Count; i++){
            Console.WriteLine(products[i]);
        }
    }

    public void AddToCart(int ProductId,int Quantity){
        find(pid);
    }

    public Product find(int pid){
        foreach(Product p in products){
            if(p.ProductId == pid){
                return p;
            }
        }
        return null;
    }
}

public class HelloWorld {
    public static void Main(string[] args) {
        Console.WriteLine ("Try clicking the Run button.");
    }
}
