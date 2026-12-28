class QueueExample
{
    public void display()
    {
        Queue<dynamic> q = new();
        q.Enqueue("Heyyyyyyyyyyyy");
        q.Enqueue(true);
        q.Enqueue(10);
        q.Enqueue(20);
        q.Enqueue(30);

        Console.WriteLine(q.Peek());     // 10
        Console.WriteLine(q.Dequeue());  // 10
        Console.WriteLine(q.Contains(20)); // True
        Console.WriteLine(q.Count);      // 2

        q.Clear();
    }
}