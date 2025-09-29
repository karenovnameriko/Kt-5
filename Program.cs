//1.Напишите интерфейс IAnimal, который содержит свойство Name и метод MakeSound.
//Затем напишите классы Dog и Cat, которые реализуют этот интерфейс и переопределяют метод MakeSound соответственно.

//2. Напишите интерфейс IShape, который содержит свойства Area и Perimeter.
//Затем напишите классы Circle, Rectangle и Triangle, которые реализуют этот интерфейс и вычисляют
//свои площади и периметры по заданным параметрам.

//3. Напишите интерфейс IComparable<T>, который содержит метод CompareTo(T other), который возвращает целое число,
//указывающее, как данный объект сравнивается с другим объектом того же типа. Затем напишите классы Student и Book, которые реализуют
//этот интерфейс и сравниваются по своим свойствам, таким как Name, Age, Grade, Title, Author и Price.

using System;
using System.Diagnostics;

namespace KT5
{
    //Задание 3
   
    public class Student : IComparable<Student>
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double Grade { get; set; }
        public Student(string name, int age, double grade )
        {
            Name = name;
            Age = age;
            Grade = grade;
        }
        public int CompareTo(Student other)
        {
            if (this.Grade != other.Grade)
                return other.Grade.CompareTo(this.Grade);

            if (this.Age != other.Age)
                return this.Age.CompareTo(other.Age);

            return string.Compare(this.Name, other.Name, StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return $"{Name}, {Age} лет, оценка: {Grade}";
        }
    }

    public class Book : IComparable<Book>
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public Book(string title,string author, double price)
        {
            Title = title;
            Author = author;
            Price = price;
        }
        public int CompareTo(Book other)
        {
            int authorComparison = string.Compare(this.Author, other.Author, StringComparison.Ordinal);
            if (authorComparison != 0)
                return authorComparison;

            int titleComparison = string.Compare(this.Title, other.Title, StringComparison.Ordinal);
            if (titleComparison != 0)
                return titleComparison;

            return this.Price.CompareTo(other.Price);
        }

        public override string ToString()
        {
            return $"'{Title}' - {Author}, {Price:C}";
        }
    }


    //Задание 2
    public interface IShape
    {
        double Area { get; }
        double Perimeter { get; }
    }
    public class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            if (radius <= 0)
                throw new ArgumentException("Радиус должен быть положительным!");
            Radius = radius;
        }
        public double Area => Math.PI * Radius * Radius;

        public double Perimeter => 2 * Math.PI * Radius;
    }
    public class Rectangle : IShape
    {
        public double Width{ get; set; }
        public double Height { get; set; }
        public Rectangle(double width, double height)
        {
            if (width <= 0)
                throw new ArgumentException("Ширина должна быть положительным числом!", nameof(width));

            if (height <= 0)
                throw new ArgumentException("Высота должна быть положительным числом!", nameof(height));
            Width = width;
            Height = height;
        }
        public double Area => Width*Height;

        public double Perimeter => 2*(Width+Height);

    }
    public class Triangle : IShape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public Triangle(double a,double b, double c)
        {
            if (a <= 0 || b <= 0 ||c  <= 0)
                throw new ArgumentException("Все стороны треугольника должны быть положительными!");

       
            if (a + b <= c || a+ c<= b || b + c <= a)
                throw new ArgumentException("Треугольник с такими сторонами не существует!");
            A = a;
            B = b;
            C = c;
        }
        public double Area => Math.Sqrt(((A + B + C) / 2) * (((A + B + C) / 2) - A) * (((A + B + C) / 2) - B) * (((A + B + C) / 2) - C));
        public double Perimeter => A + B + C;
    }



    //Задание 1
    public interface IAnimal
    {
        string Name { get; set; }
        void MakeSound();
    }

    public class Dog : IAnimal
    {
        public string Name { get; set; }
        public Dog(string name)
        {
            Name = name;
        }
        public void MakeSound()
        {
            Console.WriteLine($"{Name} говорит: Гав! Гав!");
        }
    }

    public class Cat : IAnimal
    {
        public string Name { get; set; }

        public Cat(string name)
        {
            Name = name;
        }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} говорит: Мяу...Мяу");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IAnimal dog = new Dog("Бобик");
            IAnimal cat = new Cat("Мурка");
            dog.MakeSound();
            cat.MakeSound();
            Console.WriteLine();
            IShape circle = new Circle(5);
            IShape rectangle = new Rectangle(4, 6);
            IShape triangle = new Triangle(5, 4, 5);
            Console.WriteLine($"Круг: {circle.Area:F2}");
            Console.WriteLine($"Прямоугольник: {rectangle.Area:F2}");
            Console.WriteLine($"Треугольник: {triangle.Area:F2}");
            Console.WriteLine($"Круг: {circle.Perimeter:F2}");
            Console.WriteLine($"Прямоугольник: {rectangle.Perimeter:F2}");
            Console.WriteLine($"Треугольник: {triangle.Perimeter:F2}");
            Console.WriteLine();


            Student[] students = {
            new Student("Анна", 20, 4.8),
            new Student("Иван", 22, 4.5),
            new Student("Мария", 19, 4.8),
            new Student("Петр", 21, 4.3)
        };

            // Сортируем студентов (использует CompareTo)
            Array.Sort(students);

            // Выводим отсортированный список
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
            Book[] books = {
            new Book("Преступление и наказание", "Достоевский", 450),
            new Book("Война и мир", "Толстой", 1200),
            new Book("Анна Каренина", "Толстой", 800),
            new Book("Идиот", "Достоевский", 500)
            };
            Array.Sort(books);
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            Student student1 = new Student("Алексей", 20, 4.6);
            Student student2 = new Student("Дмитрий", 21, 4.6);

            int result = student1.CompareTo(student2);

            Console.WriteLine($"Сравнение студентов: {result} ({GetComparisonText(result)})");

            Book book1 = new Book("1984", "Оруэлл", 350);
            Book book2 = new Book("Скотный двор", "Оруэлл", 300);

            result = book1.CompareTo(book2);

            Console.WriteLine($"Сравнение книг: {result} ({GetComparisonText(result)})");

            static string GetComparisonText(int result)
            {
                return result < 0 ? "меньше" : result > 0 ? "больше" : "равно";
            }


        }

    }
}