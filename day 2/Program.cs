/* 1 */
/*int i = 1;
while (i <= 20)
{
    Console.WriteLine(i);
    i++;
}*/

/* 2 */
/*for (int i = 1; i <= 50; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}
*/
/* 3 */
/*Console.WriteLine("sheiyvane ricxvi : ");
int n = int.Parse(Console.ReadLine()!);
int sum =0;

for(int i = 1; i <= n; i++)
{
    sum += i;
};
Console.WriteLine($"sum : {sum}");*/
/* 4 */

/*int num = 7;
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{num} X {i} : {num * i}");
}*/

/* 5 */

/*int pass = 1234;
int userInpPass = 0;

do
{
    Console.WriteLine("sheiyvane paroli : ");
    userInpPass = int.Parse(Console.ReadLine()!);

    if (userInpPass != pass)
    {
        Console.WriteLine("araswori parolia");
    }
}
while (userInpPass != pass);*/

/* 6 */

/*int[] array = { 1, 2, 3, 4, 5 };

foreach (int g in array)
{
    Console.WriteLine(g);
}
int total = 0;

for (int i = 0; i < array.Length; i++)
{
    total = total + array[i];
}
Console.WriteLine($"total : {total}");

int avg = total / array.Length;
Console.WriteLine($"avg : {avg}");

int min = array[0];
Console.WriteLine($"min : {min}");

int max = array[array.Length - 1];
Console.WriteLine($"max : {max}");*/


/* 7 */
/*
Random rand = new Random();
int[] numbers = new int[10];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = rand.Next(1, 101);
    Console.WriteLine(numbers[i]);
    

    if (numbers[i] < 50)
    {
        Console.WriteLine(numbers[i]);
    }
    else 
    {
        Console.WriteLine($"more than 50 - {numbers[i]}");
    }
}*/

/* 8 */
/*List<int> odd = new List<int>();
List<int> all = new List<int>();

while (true) 
{
    Console.WriteLine("sheiyvane ricxvebi");
    int userInput = int.Parse(Console.ReadLine()!);

    if ( userInput == 0) 
    {
        break;
    }
    else 
    {
        if(userInput % 2 != 0)
        {
            odd.Add(userInput);
        }
        else
        {
            all.Add(userInput);
        }
    }
}
foreach (int i in odd)
{
    Console.WriteLine($"odd numbers : {i}");
}
foreach (int i in all)
{
    Console.WriteLine($"all numbebrs : {i}");
}
*/

/* 9 */
/*int userTry = 0;
Random rand = new Random();
int randomNum = rand.Next(1, 101);

while (true) 
{
    Console.WriteLine("sheiyvane ricxvi 1-100mde : ");
    int userNum = int.Parse(Console.ReadLine()!);
    userTry++;
    if (userNum == randomNum) 
    {
        Console.WriteLine($"shen gamoicani da es ricxvi iyo {randomNum}");
        Console.WriteLine($"shen gamoicani da amdeni cda gamoiyene : {userTry}");
        break;
    }
    else 
    {
        if(userNum > randomNum) 
        {
            Console.WriteLine("sheni ricxvi metia");
        }
        else if (userNum < randomNum)
        {
            Console.WriteLine("sheni ricxvi naklebia");
        }

    }
}*/