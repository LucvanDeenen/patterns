

using CompositePattern;
using File = CompositePattern.File;

// Define folders
var drive = new Folder("C");
var user = new Folder("User");
drive.Add(user);

var standard = new Folder("default");
var personal = new Folder("lvdeenen");
user.Add(standard);
user.Add(personal);

var hosts = new File(19, "Hosts", "127.0.0.1 localhost");
var home = new Folder("Home");
personal.Add(hosts);
personal.Add(home);

var repos = new Folder("repos");
home.Add(repos);

var python = new Folder("hello_py!");
var designPatterns = new Folder("design_patterns");
repos.Add(python);
repos.Add(designPatterns);

var readme = new File(8, "README.md", "Hello World!");
python.Add(readme);
designPatterns.Add(readme);

// Use composite pattern
var size = drive.GetSize();
Console.WriteLine($"Size: {size} bytes\n");

var fileContents = drive.GetContent();
Console.WriteLine($"Contents: \n{drive.GetName()}{fileContents}");