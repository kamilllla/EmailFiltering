using System.Text.Json;
namespace EmailFiltering;

public class JsonRuleProvider : IRuleProvider
{
    private class RuleDto
    {
        public string domain { get; set; } = "";
        public string[] substitution { get; set; } = [];
        public string[] exclusions { get; set; } = [];
    }

    private readonly Dictionary<string, DomainRule> _rules = new();

    public JsonRuleProvider(string path)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var json = File.ReadAllText(path);
        var items = JsonSerializer.Deserialize<List<RuleDto>>(json, options);

        if (items == null)
            throw new InvalidOperationException("rules.json пуст или повреждён");

        foreach (var item in items)
        {
            var domain = item.domain.Trim().ToLowerInvariant();
            var substitution = AddressListParser.Parse(string.Join(";", item.substitution));
            var exclusions = AddressListParser.Parse(string.Join(";", item.exclusions));

            _rules[domain] = new DomainRule(domain, substitution, exclusions);
        }
    }

    public DomainRule? GetRule(string domain)
    {
        _rules.TryGetValue(domain, out var rule);
        return rule;
    }
}