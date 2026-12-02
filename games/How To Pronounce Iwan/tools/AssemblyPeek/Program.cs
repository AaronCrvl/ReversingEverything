using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

if (args.Length == 0)
{
    Console.WriteLine("Usage: AssemblyPeek <assembly.dll> [type filter]");
    return;
}

var filter = args.Length > 1 ? args[1] : string.Empty;

using var stream = File.OpenRead(args[0]);
using var peReader = new PEReader(stream);
var reader = peReader.GetMetadataReader();

foreach (var typeHandle in reader.TypeDefinitions)
{
    var type = reader.GetTypeDefinition(typeHandle);
    var name = reader.GetString(type.Name);
    var ns = reader.GetString(type.Namespace);

    if (name == "<Module>" || !name.Contains(filter, StringComparison.OrdinalIgnoreCase))
        continue;

    Console.WriteLine(string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}");

    foreach (var fieldHandle in type.GetFields())
    {
        var field = reader.GetFieldDefinition(fieldHandle);
        Console.WriteLine($"  field   {reader.GetString(field.Name)}");
    }

    foreach (var methodHandle in type.GetMethods())
    {
        var method = reader.GetMethodDefinition(methodHandle);
        Console.WriteLine($"  method  {reader.GetString(method.Name)}()");
    }

    Console.WriteLine();
}
