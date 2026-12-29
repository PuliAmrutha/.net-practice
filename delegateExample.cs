using System;

delegate int Operation(int a, int b);

class MainClass
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public void performOperation()
    {
        Operation op = Add;
        Console.WriteLine(op(10, 20));
    }
}
delegate void Notification();
class Laptop
{
    void SendMail()
    {
        Console.WriteLine("Email send");
    }
    void sendSmS()
    {
        Console.WriteLine("SMS send Successfully");
    }
     public void Notify()
    {
        Notification refer=SendMail;
        refer+=sendSmS;
        refer();


        refer-=sendSmS;
        refer();
    }
}