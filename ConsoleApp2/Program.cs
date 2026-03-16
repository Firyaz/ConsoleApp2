//class Program
//{ static void Main()
//    {int myNum = 9;
//   ProcessNumber(ref myNum, out bool isEven, out bool isSuccess);
//   Console.WriteLine($"Netice: {myNum}");
//   Console.WriteLine($"Cutdurmu: {isEven}");
//   Console.WriteLine($"Ugurlu: {isSuccess}");
//    }
//static void ProcessNumber(ref int number, out bool isEven, out bool isSuccess)
//{ number = number * 2;
//isEven = (number % 2 == 0);
//isSuccess = true;
//}
//}
//class Program
//{ static void GetMinMax(int[] arr, out int min, out int max)
// { min = arr[0];
//   max = arr[0];
//foreach (int num in arr)
// { if (num < min)
//   { min = num; }
//     if (num > max)
//            { max = num;}
//}
//}
//    static void Main()
//    { int[] numbers = { 10, 5, 20, 3, 40 };
//      GetMinMax(numbers, out int minVal, out int maxVal);
//      Console.WriteLine($"Ən kiçik: {minVal}"); 
//      Console.WriteLine($"Ən böyük: {maxVal}"); 
//}
//}
//class Program
//{ 
//    static void Main()
//    {int[] numbers = { 10, 20, 30 };
//        Console.Write("Metoddan evvel: ");
//        foreach (int n in numbers) Console.Write(n + " ");
//        Console.WriteLine();
//        IncreaseAll(ref numbers, 5);
//        Console.Write("Metoddan sonra: ");
//        foreach (int n in numbers) Console.Write(n + " ");
//        Console.WriteLine();
//    }
//    static void IncreaseAll(ref int[] arr, int value)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        { arr[i] += value; }
//    }
//}
//class Program
//{ static void Main()
//    { double myBalance = 100.0;
// Console.WriteLine($"Opening Balance: {myBalance}");
// Withdraw(ref myBalance, 40.0);
//  Console.WriteLine($"After a successful wthdrawal: {myBalance}");
//Withdraw(ref myBalance, 200.0);
// Console.WriteLine($"Final balance: {myBalance}");
// }
// static void Withdraw(ref double balance, double amount)
//{ if (balance >= amount)
// { balance -= amount;
// Console.WriteLine($"{amount}was withdrawn.");
//}
// else
// { Console.WriteLine("Not enough balance!");
//}
//}
//}
//class Product
//{public string Name;
//public double Price;
//public void ShowInfo()
//{ Console.WriteLine($"Product name: {Name},Price: {Price} AZN");
//}
//}
//class Book : Product
//{public string Author;
//}
//class Program
//{static void Main()
//{ Book myBook = new Book();
//myBook.Name = "Chess";     
//myBook.Price = 17.40;        
//myBook.Author = "Stefan Zweig"; 
//myBook.ShowInfo();
//}
//}