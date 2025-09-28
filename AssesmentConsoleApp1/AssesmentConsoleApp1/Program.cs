// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

Console.WriteLine("hello");

int a = 10;
Console.WriteLine("This is num 1: {0}", a);
int b = 20;
Console.WriteLine("This is num 2: {0}", b);
Console.WriteLine("This is num1 + num2: {0}", a + b);
Console.WriteLine("This is num1 - num2: {0}", b - a);
Console.WriteLine("This is num1 * num2: {0}", a * b);
Console.WriteLine("This is num1 / num2: {0}", b / a);

Console.WriteLine(" ");

if (a + b > b - a)
{
    Console.WriteLine("Addition is greater: {0}", a + b);
}
else
{
    Console.WriteLine("Addition is not greater: {0}", b - a);
}

Console.WriteLine(" ");

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Soumik {0}", i + 1);
}

Console.WriteLine(" ");

int n = 100;
int m = 1;
while (n > 0)
{
    if (m % 2 == 0)
    {
        Console.WriteLine(m);
    }
    m += 1;
    n -= 1;
}

Console.WriteLine(" ");

int k = 100;
int l = 1;
do
{
    if (l % 2 != 0)
    {
        Console.WriteLine(l);
    }
    k -= 1;
    l += 1;
} while (k > 0);

Console.WriteLine(" ");

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("{0} x {1} = {2}", 7, i, 7 * i);
}

Console.WriteLine(" ");

int c = 1;
while (c <= 10)
{
    Console.WriteLine("{0} x {1} = {2}", 8, c, 8 * c);
    c += 1;
}

Console.WriteLine(" ");

int d = 1;
do
{
    Console.WriteLine("{0} x {1} = {2}", 5, d, 5 * d);
    d += 1;
} while (d <= 10);

Console.WriteLine(" ");

for (int i = 100; i > 0; i -= 3)
{
    Console.WriteLine(i);
}

Console.WriteLine(" ");

int num1 = 4, num2 = 5, num3 = 9;
Console.WriteLine("{0}, {1}, {2}", num1, num2, num3);

Console.WriteLine(" ");

int num4 = 3, num5 = 8, num6 = 6;
Console.WriteLine(num4);
Console.WriteLine(num5);
Console.WriteLine(num6);

Console.ReadLine();