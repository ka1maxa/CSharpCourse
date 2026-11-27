/* 1 */
/*Console.WriteLine("sheiyvane sheni saxeli : ");
string? userName = Console.ReadLine();

Console.WriteLine("sheiyvane sheni asaki : ");
int userAge = int.Parse(Console.ReadLine()!);

Console.WriteLine($"gamarjoba {userName}, shen xar {userAge} wlis !");*/

/* 2 */
/*Console.WriteLine("sheiyvane pirveli ricxi : ");
int userFirstNum = int.Parse(Console.ReadLine()!);

Console.WriteLine("sheiyvane meore ricxi : ");
int userSecondtNum = int.Parse(Console.ReadLine()!);

double Plus = userFirstNum + userSecondtNum;
double Minus = userFirstNum - userSecondtNum;
double multiplication = userFirstNum * userSecondtNum;
double Division = (double)userFirstNum / userSecondtNum;

Console.WriteLine($"mimateba - {Plus}");
Console.WriteLine($"gamokleba - {Minus}");
Console.WriteLine($"gamrvaleba - {multiplication}");
Console.WriteLine($"gayofa - {Division}");*/


/* 3 */
/*Console.WriteLine("sheiyvane ricxvi : ");
int userNum = int.Parse(Console.ReadLine()!);

if (userNum % 2 == 0)
{
    Console.WriteLine("luwi");
}
else
{
    Console.WriteLine("kenti");
}
if(userNum > 0) 
{
    Console.WriteLine("dadebitia");
}
else if(userNum < 0)
{
    Console.WriteLine("uaryofiti");
}
else
{
    Console.WriteLine(" 0 is tolia");
}
*/
/* 4 */
/*Console.WriteLine("sheiyvane qula minimum 0 da maqsimum 100 : ");
int userPoint = int.Parse(Console.ReadLine()!);
if (userPoint < 0 || userPoint > 100)
{
    Console.WriteLine("wrong point");
}
else
{
    if (userPoint >= 91)
    {
        Console.WriteLine("A");
    }
    else if (userPoint >= 81)
    {
        Console.WriteLine("B");
    }
    else if (userPoint >= 71)
    {
        Console.WriteLine("C");
    }
    else if (userPoint >= 61)
    {
        Console.WriteLine("D");
    }
    else if (userPoint >= 51)
    {
        Console.WriteLine("E");
    }
    else
    {
        Console.WriteLine("FAILED");
    }
}*/
/* 5 */
/*using System.Text;

Console.WriteLine("sheiyvane qula romelic iqneba 0dan 100-is chatvlit : ");
int userPoint = int.Parse(Console.ReadLine()!);

switch (userPoint) 
{
    case < 0 or > 100:
        Console.WriteLine("WRONG NUMBER");
        break;
    case >= 91:
        Console.WriteLine("A");
        break;
    case >= 81:
        Console.WriteLine("B");
        break;
    case >= 71:
        Console.WriteLine("C");
        break;
    case >= 61:
        Console.WriteLine("D");
        break;
    case >= 51:
        Console.WriteLine("E");
        break;
    default:
        Console.WriteLine("FAILED");
        break;
}*/

/* 6 */
/*Console.WriteLine("sheiyvane weli : ");
int userInpAge = int.Parse(Console.ReadLine()!);

bool T = (userInpAge % 4 == 0 && userInpAge % 100 != 0) || userInpAge % 400 == 0;

if (T)
{
    Console.WriteLine($"nakiani {userInpAge}");
}
else 
{
    Console.WriteLine($"araa nakiani {userInpAge}");
}
*/

/* 7 */
/*int a = 7;
int b = 3;

bool first = !(a > 5 && b > 5);
bool second = a <= 5 || b <= 5;

Console.WriteLine(first);
Console.WriteLine(second);*/

/* 8 */
/*Console.WriteLine("sheiyvane pirveli ricxvi");
double firstNum = double.Parse(Console.ReadLine()!);

Console.WriteLine("sheiyvane operatori : +,-,*,/");
string? Operator = Console.ReadLine();

Console.WriteLine("sheiyvane meore ricxvi");
double secondNum = double.Parse(Console.ReadLine()!);

double res;

switch (Operator) 
{
    case "+":
        res = firstNum + secondNum;
        Console.WriteLine($"result : {res}");
        break;

    case "-":
        res = firstNum - secondNum;
        Console.WriteLine($"result : {res}");
        break;

    case "*":
        res = firstNum * secondNum;
        Console.WriteLine($"result : {res}");
        break;

    case "/":
        if(secondNum == 0) 
        {
            Console.WriteLine("ERROR");
        }
        else 
        {
            res = firstNum / secondNum;
            Console.WriteLine($"result : {res}");
        }
        break;
    default:
        Console.WriteLine("wrong operator");
        break;
}
*/