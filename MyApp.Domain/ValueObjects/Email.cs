namespace MyApp.Domain.ValueObjects;

public sealed record Email(string Value)
{
    public override string ToString() => Value;
    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException("Invalid email format.", nameof(value));
        return new Email(value.Trim());
    }
}
