// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int myNumber = 10;
Console.WriteLine(myNumber);


string myName = "John";
int sum = 0;

for (var i = 0; i < myName.Length; i++)
{
    Console.WriteLine(myName[i]);
    Console.WriteLine((int)myName[i]);
    sum = sum + (int)myName[i];
}

Console.WriteLine(sum);

float myFloat = 14.56f;

decimal myDecimal = 15.98m;

double myDouble = 16.78;

List<Person> People = [];

while (true)
{
    Console.WriteLine("""
    Please choose an option from the menu:
        1. Create new person.
        2. List all people.
        3. Exit
    """);
    int choice;
    while (!int.TryParse(Console.ReadLine(), out choice))
    {
        Console.WriteLine("Please make a valid choice");
    }
    switch (choice)
    {
        case 1:
            {
                Console.WriteLine("Please Type your Name:");
                var name = Console.ReadLine();

                Console.WriteLine("Please Type your Age:");
                var age = int.Parse(Console.ReadLine());

                Console.WriteLine("Please Type your height in CM:");
                var height = double.Parse(Console.ReadLine());

                Console.WriteLine("Please Type your weight in kg:");
                var weight = double.Parse(Console.ReadLine());
                var newPerson = new Person
                {
                    Name = name,
                    Age = age,
                    Height = height,
                    Weight = weight
                };
                People.Add(newPerson);
                continue;
            }
        case 2:
            {
                People.ForEach(person => Console.WriteLine(person.PrintInfo()));
                continue;
            }
        case 3:
            return;
        default:
            {
                Console.WriteLine("Please make a valid choice");
                continue;
            }
        }
    }




class Person
{
    public string Name;
    public int Age;
    public double Height;
    public double Weight;
    public string PrintInfo()
    {
        return $"Info about {Name}:\n\tAge: {Age}\n\tHeight: {Height}\n\tWeight: {Weight}.";
    }
}