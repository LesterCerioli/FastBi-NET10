namespace FastBI.Domain.ValueObjects;

public record Cnpj
{
    public string Value { get; }

    private Cnpj(string value)
    {
        Value = value;
    }

    public static Cnpj Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("CNPJ cannot be empty", nameof(value));

        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());
        
        if (digitsOnly.Length != 14)
            throw new ArgumentException("CNPJ must have 14 digits", nameof(value));

        if (!IsValidCnpj(digitsOnly))
            throw new ArgumentException("Invalid CNPJ", nameof(value));

        return new Cnpj(FormatCnpj(digitsOnly));
    }

    private static bool IsValidCnpj(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return false;

        int[] multiplicador1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        string tempCnpj = cnpj.Substring(0, 12);
        int soma = 0;

        for (int i = 0; i < 12; i++)
            soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];

        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        tempCnpj += digito1;
        soma = 0;
        for (int i = 0; i < 13; i++)
            soma += int.Parse(tempCnpj[i].ToString()) * multiplicador2[i];

        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        return cnpj.EndsWith($"{digito1}{digito2}");
    }

    private static string FormatCnpj(string digits)
    {
        return $"{digits.Substring(0, 2)}.{digits.Substring(2, 3)}.{digits.Substring(5, 3)}/{digits.Substring(8, 4)}-{digits.Substring(12, 2)}";
    }

    public static implicit operator string(Cnpj cnpj) => cnpj.Value;
    public static explicit operator Cnpj(string value) => Create(value);
    
    public override string ToString() => Value;
}