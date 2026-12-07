using Day_5;
using Day_5.bankSystem;
/* 1 */
/*inh*/
/*Dog dog1 = new Dog("mura");
dog1.Eat();
dog1.Bark();*/

/* 2 */
/*override*/
/*Animal[] animals = new Animal[3] { new Dog("mura"), new Cat("knato"), new Animal("giusha ganabi") };

foreach(Animal animal in animals)
{
    animal.MakeSound();
}*/

/* 3 */

/*List<Person> people = new List<Person>
{
    new Person("john", 20),
    new Person("jane", 25),
    new Person("Ana", 20),
};
foreach(Person peoples in people)
{
    Console.WriteLine(peoples);
}*/

/* 4 */
/*Employee e = new Employee("John", 50000);
Manager m = new Manager("Jane", 60000, "HR");
e.GetInfo();
m.GetInfo();*/

/* 5 */

/*Calculator calcInt = new Calculator();
Console.WriteLine(calcInt.Add(5, 10));
Console.WriteLine(calcInt.Add(3.4, 2.4));
Console.WriteLine(calcInt.Add(5, 10,15));*/

/* 6 */
/*for(int i  = 0; i < 5; i++) 
{
    Students students = new Students();
}
Console.WriteLine(Students.Count);*/

/* 7 */

/*string reversed = StringHelper.ReverseString("gio");
int vowels = StringHelper.CountVowels("gio");
Console.WriteLine($"Reversed: {reversed}, Vowels: {vowels}");*/


/* 8 */

/*List<AbstractClassShape> shapes = new List<AbstractClassShape>
{
    new Circle { R = 5 },
    new Rectangle { W = 4, H = 6 }
};
foreach(AbstractClassShape shape in shapes) 
{
    Console.WriteLine($"Area: {shape.Area()}, Rectangle: {shape is Rectangle}");
}*/

/* 9 */

/*SavingsAccount acc = new SavingsAccount("John", 1000m, 5m);
Console.WriteLine($"sawyisi : {acc.balance}");

try 
{
    acc.Withdraw(5000);
}
catch(ArgumentException ex) 
{
    Console.WriteLine($"error  : {ex.Message}");
}

try 
{
    acc.Deposit(-200);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"error  : {ex.Message}");
}

acc.Deposit(500);
Console.WriteLine($"shetanis shemdeg : {acc.balance}");

acc.Withdraw(200);
Console.WriteLine($"gamotanis mere : {acc.balance}");

acc.AddInterest();
Console.WriteLine($"procentis shemdeg : {acc.balance}");
*/
