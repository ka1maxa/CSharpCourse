/* 1 */
/*int Max(int a, int b)
{
    if(a > b) 
    {
        return a;
    }
    else 
    {
        return b;
    }
}
int res = Max(5, 10);
Console.WriteLine(res);*/

/* 2 */

/*bool isPrime(int n)
{
    for(int i = 2; i < n; i++) 
    {
        if(n % i == 0 && i % 1 == 0) 
        {
            return false;
        }
    }
    return true;
}
bool res = isPrime(8);
Console.WriteLine(res);*/

/* 3 */

/*int Sum(int[] arr) 
{
    int sum = 0;
    foreach(int num in arr) 
    {
        sum = sum + num;
    }
    return sum;
}
int[] arr = { 4, 8, 15, 16, 23, 42 };
int res = Sum(arr);
Console.WriteLine(res);

double average(int[] arr) 
{
    int sum = 0;
    foreach(int num in arr) 
    {
        sum = sum + num;
    }
    return (double)sum / arr.Length;
}   
double avgRes = average(arr);
Console.WriteLine(avgRes);*/

/* 4 */

/*string reverse(string s) 
{
    string[] reverse = s.Split(' ');
    Array.Reverse(reverse);
    return string.Join(' ', reverse);
}
string s = reverse("Hello, World!");
Console.WriteLine(s);

bool IsPalindrome(string s)
{
    string reversed = reverse(s);
    if(s == reversed)
    {
        return true;
    }
    else
    {
        return false;
    }
}
bool str = IsPalindrome("racecar");
Console.WriteLine($"res : {str}");*/

/* 5 */

/*void swap(ref int a, ref int b)
{
    if(a == 3 && b == 7)
    {
        int Swap = a;
        a = b;
        b = Swap;
    }
    return;
}
Console.WriteLine("sheiyvane pirveli ricxvi : ");
int a = int.Parse(Console.ReadLine()!);

Console.WriteLine("sheiyvane pirveli ricxvi : ");
int b = int.Parse(Console.ReadLine()!);
swap(ref a, ref b);
Console.WriteLine($"After swap: a = {a}, b = {b}");*/

/* 6 */

/*void MinMax(int[] arr, out int min, out int max) 
{
    min = arr[0];
    max = arr[0];
    foreach(int num in arr) 
    {
        if(num < min) 
        {
            min = num;
        }
        if(num > max) 
        {
            max = num;
        }
    }
    return;
}
int[] arr = { 8, 2, 9, 1, 5 };
int min, max;
MinMax(arr, out min, out max);
Console.WriteLine($"min : {min}, max : {max}");*/

/* 7 */

/*int Factorial(int n) 
{
    if(n == 0)
    {
        return 1;
    }
    else 
    {
        for(int i = n-1; i > 0; i--) 
        {
            n = n * i;
        }
    }
    return n;
}
int res = Factorial(5);
Console.WriteLine(res);*/

/* 8 */

/*int Fib(int n) 
{
    if(n <= 1)
    {
        return n;
    }
    return Fib(n - 1) + Fib(n - 2);
}
for(int i = 0; i < 10; i++)
{
    Console.WriteLine(Fib(i));
}*/

/* 9 */

/*Console.WriteLine("sheiyvane pirveli ricxvi: ");
int a = int.Parse(Console.ReadLine()!);

Console.WriteLine("sheiyvane meore ircxvi");
int b = int.Parse(Console.ReadLine()!);

try 
{
    int result = a / b;
    Console.WriteLine($"result : {result}");
}
catch(FormatException ex)
{
    ex = new FormatException("es ar aris ricxvi");
    Console.WriteLine(ex.Message);
}
catch (DivideByZeroException ex)
{
    ex = new DivideByZeroException("0ze gayofa ar sheileba");
    Console.WriteLine(ex.Message);
}
*/

/* 10 */

/*int ParseAge(string txt)
{
    int age = int.Parse(txt);
    if (age < 0 || age > 150)
    {
        throw new ArgumentException("asaki 0dan 150mde unda iys");
    }
    return age;
}
Console.WriteLine("sheiyvane sheni asaki : ");
string? input = Console.ReadLine();

try
{
    int age = ParseAge(input);
    Console.WriteLine($"age : {age}");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
catch (FormatException)
{
    Console.WriteLine("araa ricxvi");
}
*/


