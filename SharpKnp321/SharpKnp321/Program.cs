//Колекціі 
//масиви:однотипні, послідновні, фіксованого розміру
//колекціі: можуть містити різні типи, варіативний розмір

using System.Text;

List<String> list = [];
list.Add("str1");
list.Add("str2");
list.Add("str3");

// List.Remove("str2");
list.RemoveAt(0);
foreach (String s in list)
{
    Console.WriteLine(s);
}

LinkedList<String> list2 = [];
list2.AddLast("str1");
list2.AddFirst("str0");

foreach (String s in list2)
{
    Console.WriteLine(s);
}


// Асоціативні масиви, словники
Dictionary<String, String> map = [];
map.Add("key 1", "value 1");
map["key 2"] = "value 2";
foreach (var pair in map)
{
    Console.WriteLine("{0} {1}", pair.Key, pair.Value);
}

// String - immutable
String str = " ";
foreach (String s in list)
{
    str += s;
}
Console.WriteLine(str);

StringBuilder sb = new();
foreach (String s in list)
{
    sb.Append(s);
}
Console.WriteLine(sb.ToString());


 


/*int[] arr = new int[10];
foreach (int el in arr)
{
   Console.WriteLine(el); 
}

for (int i = 0; i < arr.Length; i++)
{
   Console.WriteLine(arr[1]);
}
arr[0] = default;
int[][] arr2 = new int[5][];
for (int i = 0; i < 5; i += 1)
{
    arr2[i] = new int[4];
}

foreach (var el in arr2)
{
    foreach (var w in el)
    {
        Console.WriteLine(w + " ");
    }
    Console.WriteLine();
}

int[,] arr3 = new int[3, 4];
for (int i = 0; i < 3; ++i)
{
    for (int j = 0; j < 4; ++j)
    {
        Console.Write(arr3[i, j]);
    }
    Console.WriteLine();
}

String[] strings = { "s1, s2" };
String[] s2 = { "s1, s2" };

return;
*/




/* Console.WriteLine("Enter your name: "); //Виведення без переводу рядка
String? name = Console.ReadLine(); //Введення в консоль
if (String.IsNullOrEmpty(name))
{
    Console.WriteLine("bye");
}
else
{
    Console.WriteLine("Hello, " + name);
}
 //Виведення з переводом рядка
// NULL - safely --  традиція у сучасних мовах програмування, згідно з якою
// розрізняються типи даних, які дозволяють значення NULL, та ті,
// які не дозволяють

// Типи даних
// Усі типи даних є нащадками загального типу Object
// через це вони мають ряд спільних методів: GetType, ToString, GetHashCode, ....
// Типи даних належать простору імен System, для скорочення інструкцій 
// існують псевдоніми типів
int x; // Псевдонім для System.Int32
System.Int32 y;
string s1;
System.String s2;
float f; // System.Single -- 32 bit
double g; // Sysytem.Double -- 64 bit
// Nullable - версії
Nullable<int> v; // повна форма
int? a;          // скорочена форма


Console.Write("How old are you? ");
String ageInput = Console.ReadLine()!; // !(наприкінці) - NUll - checker
int age = int.Parse(ageInput);
Console.WriteLine("Next year you`ll be " + (age + 1) );

Console.Write("Previous ages: ");
for (int i = 0; i < age; i++)
{
    Console.Write(i + " ");
}
Console.WriteLine();

int rem = 10 % 3; // заллишок від ділення
Console.WriteLine();
// String - Immutable - не дозволяє зміни
char c = ageInput[0]; // дозволено
// ageInput[0] = 'A' - не дозволено
*/