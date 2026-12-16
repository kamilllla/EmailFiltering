using EmailFiltering;

var provider = new JsonRuleProvider(Path.Combine(AppContext.BaseDirectory, "rules.json"));
var service = new CcSubstitutionService(provider);

EmailAddress[] Read(string label)
{
    while (true)
    {
        Console.Write($"{label} (через ';'): ");
        if (AddressListParser.TryParse(Console.ReadLine(), out var addresses, out var invalid))
            return addresses;

        Console.WriteLine($"Некорректные адреса: {string.Join(", ", invalid)}. Повторите ввод.");
    }
}

var to = Read("To");
var cc = Read("Cc");
var result = service.Process(new EmailMessage(to, cc));

Console.WriteLine("To: " + AddressListParser.Format(result.adressesTo));
Console.WriteLine("Cc: " + AddressListParser.Format(result.cC));