using System.Text.Json;
using System.Text.Json.Nodes;
using FizzBuzz;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, FizzBuzz!");

var resultsList = new List<string>();

for (int i = 1; i <= 100; i++)
{
    string output = i.ToString();

    var fizz = i % 3;
    if (fizz == 0)
    {
        output = "Fizz";
    }
    var buzz = i % 5;
    if (buzz == 0 && fizz == 0)
    {
        output = output + "Buzz";
    }
    else if (buzz == 0)
    {
        output = "Buzz";
    }

    Console.WriteLine(output);
    resultsList.Add(output);
}

SaveToDb(resultsList);

bool SaveToDb(List<string> output)
{
    // Introduce validation and sanitization here
    // ... sanitize output
    var jsonArray = JsonSerializer.Serialize(output);
    Console.WriteLine($"Saving to database: {jsonArray}");
    bool success = false;
    // Write the to DB repo:

    // Introduce Dependency Injection here instead.
    var repo = new Repository();

    success = repo.InsertFizzBuzz(jsonArray);

    return success;
}
