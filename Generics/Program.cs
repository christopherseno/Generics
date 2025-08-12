// See https://aka.ms/new-console-template for more information
using Generics;
using System.Collections.Generic;

Console.WriteLine("Hello, Generics!");
//IntArray intArray = new IntArray(3);
//intArray.Add(100);
//intArray.Add(204);
//intArray.Add(307);
//intArray.Remove(1);
//Console.WriteLine(intArray[2]);
//List list = new List();
//list.Add(100);

//BookList bookList = new BookList();
//bookList.Add(new Book());
//Book book = new Book();
//bookList.Add(book); 

//ObjectList intlist = new ObjectList();
//intlist.Add(100);
//intlist.Add(200);
//int x = intlist[1];

//ObjectList booklist = new ObjectList();
//booklist.Add(new Book());
//bookList.Add(book);

//GenericList<int> numbers = new GenericList<int>();
//numbers.Add(100);
//numbers.Add(200);

//GenericList<Book> books = new GenericList<Book>();
//books.Add(new Book());
//books.Add(book);

//List<int> mynumbers = new List<int>();
//mynumbers.Add(100);

//List<Book> mybooks = new List<Book>();
//mybooks.Add(new Book());

//DiscountCalculator<Product> myproducts = new DiscountCalculator<Product>();
//DiscountCalculator<Book> mybook = new DiscountCalculator<Book>();

var number = new Generics.Nullable<int>();
Console.WriteLine("Has Value ? " +  number.HasValue.ToString());
Console.WriteLine("value :" + number.GetValueOrDefault());

