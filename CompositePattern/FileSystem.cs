namespace CompositePattern;

public interface IFileSystem
{
    int GetSize();
    string GetName();
    string GetContent(int depth = 0);
}

public class File(int size, string name, string content) : IFileSystem
{
    public int GetSize()
    {
        return size;
    }

    public string GetName()
    {
        var indent = new string(' ', content.Length - 4);
        return $"|- {name}{indent}[{size}]";
    }

    public string GetContent(int depth = 0)
    {
        var indent = new string(' ', depth * 2);
        
        var lineSize = name.Length > content.Length ? name.Length : content.Length;
        var lines = new string('-', lineSize + 4);
        
        var spacing = new string(' ', (lineSize + 4 - content.Length) / 2);
        return $"\n{indent}|{lines}|" +
               $"\n{indent}|{spacing}{content}{spacing}|" +
               $"\n{indent}|{lines}|\n";
    }
}

public class Folder(string name) : IFileSystem
{
    private readonly List<IFileSystem> _children = [];

    public int GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }

    public string GetName()
    {
        return $"\\_ {name}\n";
    }

    public string GetContent(int depth = 0)
    {
        var indent = new string(' ', depth * 2);
        var content = "";

        foreach (var child in _children)
        {
            content += $"{indent}{child.GetName()}";
            content += child.GetContent(depth + 1);
        }

        return content;
    }

    public void Add(IFileSystem fileSystem)
    {
        _children.Add(fileSystem);
    }
}