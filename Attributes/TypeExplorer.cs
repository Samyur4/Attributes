class TypeExplorer
{
    public void Explore(Type type)
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine($"Type: {type.Name}");
        Console.WriteLine($"Full Name: {type.FullName}");
        Console.WriteLine($"Namespace: {type.Namespace ?? "N/A"}");
        Console.WriteLine("───────────────────────────────────────────────────────────");

        Type? baseType = type.BaseType;
        if (baseType != null && baseType != typeof(object))
        {
            Console.WriteLine($"Base Class: {baseType.Name}");
        }
        else
        {
            Console.WriteLine("Base Class: None (or System.Object)");
        }

        Type[] interfaces = type.GetInterfaces();
        if (interfaces.Length > 0)
        {
            Console.WriteLine($"Implemented Interfaces ({interfaces.Length}):");
            foreach (Type iface in interfaces)
            {
                Console.WriteLine($"  - {iface.Name}");
            }
        }
        else
        {
            Console.WriteLine("Implemented Interfaces: None");
        }

        System.Reflection.PropertyInfo[] properties = type.GetProperties();
        if (properties.Length > 0)
        {
            Console.WriteLine($"Properties ({properties.Length}):");
            foreach (System.Reflection.PropertyInfo prop in properties)
            {
                string getter = prop.CanRead ? "Yes" : "No";
                string setter = prop.CanWrite ? "Yes" : "No";
                Console.WriteLine($"  • {prop.Name}");
                Console.WriteLine($"    Type: {prop.PropertyType.Name}");
                Console.WriteLine($"    Getter: {getter} | Setter: {setter}");
            }
        }
        else
        {
            Console.WriteLine("Properties: None");
        }

        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine();
    }
}

