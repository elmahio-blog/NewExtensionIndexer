using System.Drawing;
using System.Text.Json;
using NewExtensionIndexer;
using NewExtensionIndexer.Models;
using Path = NewExtensionIndexer.Models.Path;
using Point = NewExtensionIndexer.Models.Point;

IEnumerable<int> numbers = Enumerable.Range(1, 10);

//Traditional accessing
//int second = numbers.ElementAt(1);

//Indexer
int second = numbers[1]; 
Console.WriteLine(second);
//////////////////////////

//User defined type
List<Product> products =
[
    new Product { Id = 1, Name = "Laptop", Price = 1200 },
    new Product { Id = 2, Name = "Mouse", Price = 25 },
    new Product { Id = 3, Name = "Keyboard", Price = 75 }
];
Product product = products[1];

Console.WriteLine(product.Name);
/////////////////////////

//Generic indexer
IEnumerable<string> countries = ["US", "UK", "Germany"];

Console.WriteLine(countries[0]); 
/////////////////////////

//Path
var path = new Path(
[
    (2, 3),
    (1, 1),
    (-1, 4)
]);

Console.WriteLine(path[0]); 
Console.WriteLine(path[1]);
Console.WriteLine(path[2]);

path[1] = new Point(10, 10);

Console.WriteLine("After updating:");

Console.WriteLine(path[0]);
Console.WriteLine(path[1]);
Console.WriteLine(path[2]);

/////////////////////////

//JSON element indexer
string json = """
{
  "order": {
    "refNo" : "ORD-78",
    "shipping": {
      "address": {
        "city": "Chicago"
      }
    }
  }
}
""";
using JsonDocument document = JsonDocument.Parse(json);
JsonElement root = document.RootElement;

// Without the indexer

/*string? refNo = root.GetProperty("order")
  .GetProperty("refNo")
  .GetString();

string? city = root.GetProperty("order")
  .GetProperty("shipping")
  .GetProperty("address")
  .GetProperty("city")
  .GetString();*/
  
string? refNo = root["order"]["refNo"].GetString();                    
string? city = root["order"]["shipping"]["address"]["city"].GetString();

Console.WriteLine($"refNo: {refNo}, city: {city}");
// With the indexer
//string? city = root["order"]["shipping"]["address"]["city"].GetString();