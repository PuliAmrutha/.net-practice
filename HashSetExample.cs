class HashSetExample
{
     public void display()
    {
        HashSet<Object> h1=new();
        h1.Add("Tomato");
        h1.Add("Potato");
        h1.Add(100);
        h1.Add(true);
        h1.Add("Angular");
        foreach(object items in h1)
        {
            Console.WriteLine(items);
        }
    }
}