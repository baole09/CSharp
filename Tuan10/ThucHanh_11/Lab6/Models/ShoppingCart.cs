namespace StoreLab.Models;
public class ShoppingCart
{
    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(x=>x.Total);
    public int Count => Items.Sum(x=>x.Quantity);
    public void AddItem(CartItem item)
    {
        if(item.Quantity<1 || item.Quantity>100)throw new ArgumentOutOfRangeException(nameof(item.Quantity));
        var old=Items.FirstOrDefault(x=>x.ProductId==item.ProductId);
        if(old is null)Items.Add(item);
        else { if(old.Quantity+item.Quantity>100)throw new ArgumentOutOfRangeException(nameof(item.Quantity));old.Quantity+=item.Quantity; }
    }
    public void UpdateQuantity(int productId,int quantity)
    {
        var item=Items.FirstOrDefault(x=>x.ProductId==productId);
        if(item is null)return;
        if(quantity<=0){Items.Remove(item);return;}
        if(quantity>100)throw new ArgumentOutOfRangeException(nameof(quantity));
        item.Quantity=quantity;
    }
    public void RemoveItem(int productId)=>Items.RemoveAll(x=>x.ProductId==productId);
}
