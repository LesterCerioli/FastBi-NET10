namespace FastBI.Domain.ValueObjects;

public record Ein
{
    public string Value { get; }

    private Ein(string value)
    {
        Value = value;
    }

    public static Ein Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("EIN cannot be empty", nameof(value));

        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());
        
        if (digitsOnly.Length != 9)
            throw new ArgumentException("EIN must have 9 digits", nameof(value));

        return new Ein(FormatEin(digitsOnly));
    }

    private static string FormatEin(string digits)
    {
        return $"{digits.Substring(0, 2)}-{digits.Substring(2, 7)}";
    }

    public static implicit operator string(Ein ein) => ein.Value;
    public static explicit operator Ein(string value) => Create(value);
    
    public override string ToString() => Value;
}