using System.Runtime.CompilerServices;

int[] arr = { 10, 20, 30, 40, 50 };
var result = from n in arr
             where n > 15
             select n;
foreach (var item in result)
{
    Console.WriteLine($"{item}");
}
string[] arr1={"Ammu","BD","CAD"};
var res=arr1.Where(n=> n.Contains("A"));
foreach (var item in res)
{
    Console.WriteLine($"{item}");
    
}
int[] a={1,2,3,4,5,6,7};
int[] b=a.Select(n=>n*n).ToArray();
Console.WriteLine(string.Join(",",b));
int[] num={10,20,30};
Console.WriteLine(num.Sum());
Console.WriteLine(num.Average());
Console.WriteLine(num.Count());
Console.WriteLine(num.Min());
Console.WriteLine(num.Max());
List<Movie> movies = new List<Movie>
{
    new Movie { title = "Salaar", Ratings = 9, Genre = "Action" },

    new Movie { title = "Pushpa 2", Ratings = 9, Genre = "Action" },

    new Movie { title = "Sita Ramam", Ratings = 10, Genre = "Romance" },

    new Movie { title = "Bahubali", Ratings = 9, Genre = "Drama" },

    new Movie { title = "Arjun Reddy", Ratings = 8, Genre = "Romance" }
};
var res3 = movies
    .Where(m => m.Ratings > 8)
    .OrderByDescending(m => m.Ratings)
    .Select(m => m.title);

foreach (var movie in res3)
{
    Console.WriteLine(movie);
}