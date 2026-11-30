/* 1 */
/*Console.WriteLine("sheiyvane sheni saxeli : ");
string? userInput = Console.ReadLine();

Console.WriteLine(userInput.Length);
Console.WriteLine(userInput.ToUpper());
Console.WriteLine(userInput.ToLower());

if(userInput.Length < 3) 
{
    Console.WriteLine(userInput);
}
else 
{
    Console.WriteLine(userInput.Substring(0, 3));
}*/

/* 2 */
/*
Console.WriteLine("shieyvane teqsi : ");
string? userInput = Console.ReadLine();

string[] parts = userInput.Split(' ');
string count = parts.Length.ToString();

Console.WriteLine(count);*/

/* 3 */

/*Console.WriteLine("shieyvane sityva");
string userInput = Console.ReadLine()!;

for(int i = userInput.Length - 1; i >= 0; i--)
{
    Console.Write(userInput[i]);
}
*/

/* 4 */

/*Console.WriteLine("sheiyvane sityva : ");
string? userInput = Console.ReadLine().ToLower();
string reversed = new string(userInput.Reverse().ToArray());
if(userInput == reversed) 
{
    Console.WriteLine("sityva palindromia");
}
else 
{
    Console.WriteLine("ar aris");
}*/

/* 5 */
/*string vowel = "aeiou";


int count = 0;

Console.WriteLine("shieyvane sityva");
string userInput = Console.ReadLine().ToLower()!;

foreach(char c in userInput)
{
    string[] vowels = new string[] { "a", "e", "i", "o", "u" };

    if (vowel.Contains(c.ToString()))
    {
        count++;
    }
};
Console.WriteLine($"vowels count : {count}");*/

/* 6 */

/*int[] array = { 42, 7, 19, 3, 88, 15 };
bool swap = true;

for (int i = 0; i < array.Length - 1; i++) 
{
    for(int j = 0; j < array.Length - i - 1; j++) 
    {
        if (array[j] > array[j + 1])
        {
            int temp = array[j];
            array[j] = array[j + 1];
            array[j + 1] = temp;

            swap = true;
        }
        if (!swap)
        {
            break;
        }
    }
   
}
Console.WriteLine($"sorted array  : {string.Join(' ', array)}");

int[] array2 = { 42, 7, 19, 3, 88, 15 };


for (int i = 0; i < array2.Length - 1; i++)
{
    for (int j = 0; j < array2.Length - i - 1; j++)
    {
        if (array2[j] > array2[j + 1])
        {
            int temp = array2[j];
            array2[j] = array2[j + 1];
            array2[j + 1] = temp;

            swap = true;
        }
        if (!swap)
        {
            break;
        }
    }

}
Array.Reverse(array2);
Console.WriteLine($"sorted array  : {string.Join(' ', array2)}");

Console.WriteLine($"{Array.IndexOf(array, 19)}");*/

/* 7 */
/*
List<int> numbers = new List<int>();
Random rand = new Random();

for(int i = 0; i < 10; i++) 
{
    numbers.Add(rand.Next(1, 101));
}
List<int> newNums = numbers.FindAll(n => n % 2 == 0);
List<int> newNumsX2 = newNums.ConvertAll(n => n * 2);

foreach (int New in newNums)
{
    Console.WriteLine($"luwebi : {New}");
}
foreach (int New in newNumsX2)
{
    Console.WriteLine($"luwebi gamravlebuli 2-ze : {New}");
}*/

