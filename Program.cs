using System.Runtime.CompilerServices;

Laptop lap1=new Laptop();
lap1.Notify();
MainClass obj3 = new MainClass();
obj3.performOperation();



ArrayList<string> a2 = new ArrayList<string>();

a2.push("Hello");
a2.push("Welcome");
a2.push("CSharp");

a2.display();

QueueExample obj = new QueueExample();
obj.display();
StackEample obj1 = new StackEample();
obj1.display();
HashSet<int> a = new() { 10, 20, 30 };
HashSet<int> b = new() { 12, 13, 14, 30 };
//-------unionwith-----------
a.UnionWith(b);
//----------intersectionwith------
a.IntersectWith(b);
//---------loop for unionwith
foreach (int i in a)
{
    Console.WriteLine(i);
}
HashSetExample hs = new HashSetExample();
hs.display();
User u1 = new User(101, "Teja", "teju@gmail.com", 98765432);//record object
User u2 = new User(102, "Rani", "rani@gmail.com", 98765433);
User u3 = new User(103, "Rajesh", "rajesh@gmail.com", 98765434);
User u4 = new User(104, "Amrutha", "amrutha@gmail.com", 98765435);
User u5 = new User(105, "Krishna", "krishna@gmail.com", 98765436);
Orders o1 = new Orders(1001, 101, "confirmed", "soap");
Orders o2 = new Orders(1002, 102, "pending", "shampoo");
Orders o3 = new Orders(1003, 103, "shipped", "laptop");
Orders o4 = new Orders(1004, 104, "delivered", "mobile");
Orders o5 = new Orders(1005, 105, "cancelled", "headphones");
Dictionary<User, Orders> details = new();//collections
details.Add(u1, o1);
details.Add(u2, o2);
details.Add(u3, o3);
details.Add(u4, o4);
details.Add(u5, o5);
Console.WriteLine(details[u1]);
Console.WriteLine(details[u2]);

DictionaryExample de = new DictionaryExample();//class object
de.display();
ListExample le = new ListExample();
le.displayList();
MovieList m1 = new MovieList("Pushpa 2", 250, "05-12-2024", 9);
MovieList m2 = new MovieList("Kalki", 200, "27-06-2024", 8);
MovieList m3 = new MovieList("Devara", 220, "27-09-2024", 7);
MovieList m4 = new MovieList("RRR", 180, "25-03-2022", 9);
MovieList m5 = new MovieList("Salaar", 200, "22-12-2023", 8);
MovieList m6 = new MovieList("Hanuman", 150, "12-01-2024", 9);
MovieList m7 = new MovieList("Bahubali 2", 250, "28-04-2017", 10);
MovieList m8 = new MovieList("Sita Ramam", 200, "05-08-2022", 9);
MovieList m9 = new MovieList("Jersey", 120, "19-04-2019", 9);
MovieList m10 = new MovieList("Arjun Reddy", 180, "25-08-2017", 8);
List<MovieList> moviesData = new List<MovieList>();
moviesData.Add(m1);
moviesData.Add(m2);
moviesData.Add(m3);
moviesData.Add(m4);
moviesData.Add(m5);
moviesData.Add(m6);
moviesData.Add(m7);
moviesData.Add(m8);
moviesData.Add(m9);
moviesData.Add(m10);
foreach (MovieList movies in moviesData)
{
    Console.WriteLine($"Name: {movies.name} and ,price:{movies.price}");
    Console.WriteLine($"Ratings: {movies.Ratings}");
}
record MovieList(string name, double price, string releaseDate, int Ratings);