
using System;
using System.Collections.Generic;

class ArrayList<T>
{
    List<T> arr = new List<T>();

    public void push(T element)
    {
        arr.Add(element);
    }

    public void display()
    {
        foreach (T a in arr)
        {
            Console.Write($"{a} ");
        }
    }
}