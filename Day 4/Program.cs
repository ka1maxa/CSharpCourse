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