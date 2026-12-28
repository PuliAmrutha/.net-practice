class StackEample
{
    public void display()
    {
        Stack<int> s1 = new();
        s1.Push(10);
        s1.Push(20);
        s1.Push(30);
        s1.Push(40);
        foreach (int i in s1)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Peek: " + s1.Peek());//40
        Console.WriteLine("Pop: " + s1.Pop());//40
        Console.WriteLine("Contains 20: " + s1.Contains(20));//true
        Console.WriteLine("Count: " + s1.Count);
    }
}