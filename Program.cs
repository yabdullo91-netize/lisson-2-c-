

// void PrintFromNumberToOne(int number)
// {
//     for (int i =number; i>0; i--)
//     {
//         System.Console.Write(i+" ");
//     }
// }
// int a=int.Parse(System.Console.ReadLine());
// PrintFromNumberToOne(a);



// int Sum(int a, int b, int c, int d)
// {
//     return a+b+c+d;
// }
// int a=int.Parse(System.Console.ReadLine());
// int b=int.Parse(System.Console.ReadLine());
// int c=int.Parse(System.Console.ReadLine());
// int d=int.Parse(System.Console.ReadLine());
// System.Console.WriteLine(Sum(a,b,c,d));


// int Reverse(int n)
// {
//     int rev=0;
//     for (int i = n; i > 0; i/=10)
//     { 
//         rev = rev * 10 + i % 10; 
//     }
//      return rev;
// }
// System.Console.WriteLine(Reverse(811));


using System.Drawing;

// void PrintStars(int n)
// {
//     for (int i = 0; i < n; i++)
//     {
//         System.Console.Write("*");
//     }
//     System.Console.WriteLine();
// }

// int size=int.Parse(Console.ReadLine());
// void PrintSquare(int size)
// {
//      for (int i = 0; i < size; i++)
//     {
//         PrintStars(size);
//     }
   
// }
// PrintSquare(size);

// void PrintRectangle(int width, int height)
// {
//      for (int i = 0; i < height; i++)
//     {
//         PrintStars(width);
//     }
// }
// PrintRectangle(17,3);

// void PrintTriangle(int size)
// {
//     for (int i = 0; i <= size; i++)
//     {
//         PrintStars(i);
//     }
// }
// PrintTriangle(4);



// void PrintStars(int n)
// {
//     for (int i = 0; i < n; i++)
//     {
//         System.Console.WriteLine("*");
//     }
// }


// void PrintSpaces(int number)
// {
//     for (int i = 0; i < number; i++)
//     {
//         System.Console.WriteLine($" ");
//     }
// }
// PrintSpaces(4);
// PrintStars(4);

// void PrintRightTriangle(int size)
// {
    
// }



//homework-----------------------------------------------------------------------------
// int EvenCount(int n)
// {
//     int cnt=0;
//     while (n>0)
//     {
//         int a = n % 10; 
//         if (n % 2 == 0)
//         {
//             cnt++;
//         }
//         n/=10;
//     }
//     return cnt;
// }



// int OddCount(int n)
// {
//     int cnt=0;
//     while (n>0)
//     {
//         int a = n % 10; 
//         if (n % 2 == 1)
//         {
//             cnt++;
//         }
//         n/=10;
//     }
//     return cnt;
// }
// int DigitCount(int n)
// {
//     int cnt=0;
//     while (n>0)
//     {
         
//         cnt++;
//         n/=10;
//     }
//     return cnt;
// }
// int SumDigit(int n)
// {
//     int cnt=0;
//     while (n>0)
//     {
//         int a = n % 10; 
//         cnt+=a;
//         n/=10;
//     }
//     return cnt;
// }
// int n = int.Parse(Console.ReadLine());
// Console.WriteLine($"Even:{EvenCount(n)}");
// Console.WriteLine($"Odd:{OddCount(n)}");
// Console.WriteLine($"Digit:{DigitCount(n)}");
// Console.WriteLine($"Sum:{SumDigit(n)}");



// int Add(int a, int b)
// {
//     return a+b;
// }
// int Subtract (int a, int b)
// {
//     return a-b;
// }
// int Multiply (int a, int b)
// {
//     return a*b;
// }
// int Division (int a, int b)
// {
//     return a/b;
// }
//  int a = int.Parse(Console.ReadLine());
//  int b = int.Parse(Console.ReadLine());

//  Console.WriteLine($"Add:{Add(a,b)}");
//  Console.WriteLine($"Subtract:{Subtract(a,b)}");
//  Console.WriteLine($"Multiply:{Multiply(a,b)}");
//  Console.WriteLine($"Division:{Division(a,b)}");


// int MinDigit (int n)
// {
//     int a=9;
//     while (n>0)
//     {
//         int b = n % 10;
//         if (b<a)
//         {
//             a=b;
//         }
//         n/=10;
//     }
//     return a;
// }

//  int n = int.Parse(Console.ReadLine());
//  int mn = MinDigit(n);
//  int mx =MaxDigit(n);
//  System.Console.WriteLine(mn+mx);
// int MaxDigit (int n)
//    {
//     int a=0;
//     while (n>0)
//     {
//         int b = n % 10;
//         if (b>a)
//         {
//             a=b;
//         }
//         n/=10;
//     }
//     return a;
//    }



//  int Pow(int x, int y)
// {
//      int res = 1;
//     for (int i = 0; i < y; i++)
//         res *= x;
//     return res;
// }
//  int x = int.Parse(Console.ReadLine());
//  int y = int.Parse(Console.ReadLine());
// int pow = Pow(x,y);
//  System.Console.WriteLine(pow);



// void Swap(ref int a, ref int b)
// {
//     int t = a;
//     a = b;
//     b = t;
// }
//  int a = int.Parse(Console.ReadLine());
//  int b = int.Parse(Console.ReadLine());
// int swap = Pow(a,b);
//  System.Console.WriteLine(swap);


// void Divisors(int x)
// {
//     for (int i = 1; i <= x; i++)
//     if (x % i == 0)
//     Console.Write(i + " ");
// }
//  int x = int.Parse(Console.ReadLine());
// int divi = Divisors(x);
//  System.Console.WriteLine(divi);



// int MinNumber(int a, int b, int c, int d)
// {
//     int min = a;
//     if (b < min) min = b;
//     if (c < min) min = c;
//     if (d < min) min = d;
//     return min;
// }

//  int a = int.Parse(Console.ReadLine());
//  int b = int.Parse(Console.ReadLine());
//  int c = int.Parse(Console.ReadLine());
//  int d = int.Parse(Console.ReadLine());
//  int mi=MinNumber(a,b,c,d);
//  System.Console.WriteLine(mi);
