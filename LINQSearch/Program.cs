using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

class User
{
    public string FullName { get; set; }
    public string Username { get; set; }
}

class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Path: ");
        string path = Console.ReadLine();
        List<User> users = new List<User>();
        using (StreamReader reader = new StreamReader(path))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split('-');
                if (parts.Length == 2)
                {
                    users.Add(new User
                    {
                        FullName = parts[0].Trim().ToLower(),
                        Username = parts[1].Trim().ToLower()
                    });
                }
            }
        }
        Console.Write("Search: ");
        string key = Console.ReadLine().ToLower();
        Stopwatch sp = new Stopwatch();

        sp.Start();
        var LINQ = users.Where(u => u.FullName.Contains(key) || u.Username.Contains(key)).ToList();
        sp.Stop();
        Console.WriteLine("LINQ - " + sp.Elapsed.TotalMilliseconds);
        foreach (var x in LINQ)
        {
            Console.WriteLine(x.FullName+" - "+x.Username);
        }
        sp.Restart();
        sp.Start();
        var ParaLINQ = users.AsParallel().Where(u => u.FullName.Contains(key) || u.Username.Contains(key)).ToList();
        sp.Stop();
        Console.WriteLine("ParaLINQ - " + sp.Elapsed.TotalMilliseconds);

        foreach (var x in ParaLINQ)
        {
            Console.WriteLine(x.FullName + " - " + x.Username);
        }
    }
}