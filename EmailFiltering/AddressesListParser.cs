namespace EmailFiltering;

public static class AddressListParser
{
    // Разбирает строку "a@x.com; b@y.com;" в массив адресов.
    // Возвращает false, если есть некорректные адреса, и отдаёт их список в invalid.
    public static bool TryParse(string? input, out EmailAddress[] addresses, out string[] invalid)
    {
        var correctAdresses = new List<EmailAddress>();
        var incorrectAdresses = new List<string>();

        foreach (var part in (input ?? "").Split(';'))
        {
            if (string.IsNullOrWhiteSpace(part)) continue;

            if (EmailAddress.TryParse(part, out var address))
                correctAdresses.Add(address!);
            else
                incorrectAdresses.Add(part.Trim());
        }

        addresses = correctAdresses.ToArray();
        invalid = incorrectAdresses.ToArray();
        return incorrectAdresses.Count == 0;
    }

    // Версия для тестов и для заведомо верных данных: при ошибке бросает исключение.
    public static EmailAddress[] Parse(string? input)
    {
        if (!TryParse(input, out var addresses, out var invalid))
            throw new FormatException("Некорректные адреса: " + string.Join(", ", invalid));
        return addresses;
    }

    // Формат вывода по ТЗ: один адрес без ';', список как "a; b;".
    public static string Format(EmailAddress[] list)
    {
        if (list.Length == 0) return "";
        if (list.Length == 1) return list[0].value;
        return string.Join("; ", list.Select(a => a.value)) + ";";
    }
}