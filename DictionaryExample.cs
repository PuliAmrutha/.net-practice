class DictionaryExample
{
    public void display()
    {
        Dictionary<int,string> d1=new();
        d1.Add(1,"Rani");
        d1.Add(2,"rajesh");
        d1.TryAdd(2,"ravi");
        d1.TryGetValue(1,out string? a);
        Console.WriteLine(a);
        Console.WriteLine(string.Join(", ", d1.Values));
    }
}
record User(int UId,string uName,string email,long phoneNo);
record Orders(int OId,int UId,string Order_status,string order_details);
