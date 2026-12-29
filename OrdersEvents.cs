class OrdersService
{
    public event Action<string>? orderPlaced;
    public void PlaceOrder(string product)
    {
        Console.WriteLine($"order placed: {product}");
        orderPlaced.Invoke(product);
    }
}
class Notifications
{
    void SendMAil()
    {
        Console.WriteLine("send mail");
    }
    void SendSMS()
    {
        Console.WriteLine("send sms");
    }
}