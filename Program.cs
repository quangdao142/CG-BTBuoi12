using CG_BTBuoi12;

Console.WriteLine("\n1. Tao lop Student");
Student s1 = new Student();
Console.Write("Nhap ten s1: ");
s1.Name = Console.ReadLine();
Console.Write("Nhap tuoi s1: ");
s1.Age = int.Parse(Console.ReadLine());
Student s2 = new Student();
Console.Write("Nhap ten s2: ");
s2.Name = Console.ReadLine();
Console.Write("Nhap tuoi s2: ");
s2.Age = int.Parse(Console.ReadLine());
Console.WriteLine($"s1 name: {s1.Name}, s1 age: {s1.Age}");
Console.WriteLine($"s2 name: {s2.Name}, s1 age: {s2.Age}");

Console.WriteLine("\n2. Rectangle");
Rectangle rect = new Rectangle();
Console.WriteLine($"Area: {rect.Area()}");
Console.WriteLine($"Perimeter: {rect.Perimeter()}");

Console.WriteLine("\n3. Constructor");
Book book = new Book("Sach hay", "Nguyen Van A", 100000);
Console.WriteLine($"Title: {book.Title}, Author: {book.Author}, Price: {book.Price}");

Console.WriteLine("\n4. Overloading Constructor: Trong file Employee.cs");

Console.WriteLine("\n5. Property: Trong file Student.cs");

Console.WriteLine("\n6. Static");
Console.WriteLine($"Tong so sinh vien: {Student.count}");

Console.WriteLine("\n7. Access Modifier: Trong file BankAccount.cs");

Console.WriteLine("\n8. this: Trong file Car.cs");

Console.WriteLine("\n9. Product");
Product product = new Product("Bim bim", 5000, 5);
Console.Write($"Total value: {product.TotalValue()}");

Console.WriteLine("\n10. Tong hop");
Student s3 = new Student("Nguyen Van B", 7.8f, 8.0f, 8.8f);
s3.Display();