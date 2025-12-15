using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Emit;

class Book
{
    [Key]
    [Required]
    [StringLength(13, MinimumLength = 10)]
    public string ISBN { get; set; } = "";

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = "";

    [Required]
    [StringLength(120)]
    public string AuthorName { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }
}

class InventoryContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=BookInventoryDb;Trusted_Connection=True;TrustServerCertificate=True"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasKey(b => b.ISBN);
        modelBuilder.Entity<Book>().Property(b => b.ISBN).IsUnicode(false);
    }
}

class Program
{
    static void Main()
    {
        using (var db = new InventoryContext())
        {
            db.Database.EnsureCreated();
        }

        while (true)
        {
            Console.WriteLine("\n=== Book Inventory ===");
            Console.WriteLine("1) Add Book");
            Console.WriteLine("2) List Books");
            Console.WriteLine("3) Find by ISBN");
            Console.WriteLine("4) Delete by ISBN");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": AddBook(); break;
                case "2": ListBooks(); break;
                case "3": FindBook(); break;
                case "4": DeleteBook(); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    static void AddBook()
    {
        Console.Write("ISBN: ");
        string isbn = (Console.ReadLine() ?? "").Trim();

        Console.Write("Name: ");
        string name = (Console.ReadLine() ?? "").Trim();

        Console.Write("Author Name: ");
        string author = (Console.ReadLine() ?? "").Trim();

        Console.Write("Description (optional): ");
        string? desc = Console.ReadLine();

        using var db = new InventoryContext();

        if (db.Books.Any(b => b.ISBN == isbn))
        {
            Console.WriteLine("That ISBN already exists.");
            return;
        }

        db.Books.Add(new Book
        {
            ISBN = isbn,
            Name = name,
            AuthorName = author,
            Description = string.IsNullOrWhiteSpace(desc) ? null : desc
        });

        db.SaveChanges();
        Console.WriteLine("Book added.");
    }

    static void ListBooks()
    {
        using var db = new InventoryContext();
        var books = db.Books.OrderBy(b => b.Name).ToList();

        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        Console.WriteLine("\n--- Books ---");
        foreach (var b in books)
        {
            Console.WriteLine($"ISBN: {b.ISBN}");
            Console.WriteLine($"Name: {b.Name}");
            Console.WriteLine($"Author: {b.AuthorName}");
            Console.WriteLine($"Description: {b.Description ?? "-"}");
            Console.WriteLine(new string('-', 35));
        }
    }

    static void FindBook()
    {
        Console.Write("Enter ISBN: ");
        string isbn = (Console.ReadLine() ?? "").Trim();

        using var db = new InventoryContext();
        var book = db.Books.FirstOrDefault(b => b.ISBN == isbn);

        if (book == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        Console.WriteLine($"\nISBN: {book.ISBN}");
        Console.WriteLine($"Name: {book.Name}");
        Console.WriteLine($"Author: {book.AuthorName}");
        Console.WriteLine($"Description: {book.Description ?? "-"}");
    }

    static void DeleteBook()
    {
        Console.Write("Enter ISBN to delete: ");
        string isbn = (Console.ReadLine() ?? "").Trim();

        using var db = new InventoryContext();
        var book = db.Books.FirstOrDefault(b => b.ISBN == isbn);

        if (book == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        db.Books.Remove(book);
        db.SaveChanges();
        Console.WriteLine("Deleted.");
    }
}