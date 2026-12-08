namespace XRechnung;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
public class FieldAttribute(string name) : Attribute
{
    public string Name { get; set; } = name;
}
