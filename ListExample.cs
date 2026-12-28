using System.Collections.Generic;
class ListExample
{
    public void displayList()
    {
        List<string> l1 = new List<string>();

        l1.Add("Puli");
        l1.Add("Ammu");
        l1.Add("reddy");
        l1.Add("krishnaa");
        Console.WriteLine(l1.Remove("html"));
        l1.AddRange("siva", "narendra");
        l1.Insert(1, "Amrutha");
        l1.RemoveAt(2);
        Console.WriteLine(l1.Contains("Ammu"));
        l1.Sort();
        foreach (string ele in l1)
        {
            Console.WriteLine(ele);
        }
        l1.Reverse();

        Console.WriteLine(l1.Count);
        List<object> l2 = new List<object>();
        l2.Add("HTML");
        l2.Add(true);
        foreach (object ele1 in l2)
        {
            Console.WriteLine(ele1);
        }

    }
}