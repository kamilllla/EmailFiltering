namespace EmailFiltering;

public class CcSubstitutionService
{
    private readonly IRuleProvider _rules;

    public CcSubstitutionService(IRuleProvider rules)
    {
        _rules = rules;
    }

    public EmailMessage Process(EmailMessage message)
    {
        var all = message.adressesTo.Concat(message.cC).ToList();
        var rules = all.Select(a => a.domain).Distinct()
            .Select(domain => _rules.GetRule(domain))
            .OfType<DomainRule>()          
            .ToList();

        var substitution = rules.SelectMany(r => r.substitution).Distinct().ToList();
        // копия исходного Cc, с которой бнеобходимо работать
        var cc = message.cC.ToList();
        bool hasException = rules.Any(r => all.Any(a => r.exclusions.Contains(a)));

        if (hasException) {
            cc.RemoveAll(a => substitution.Contains(a));
        }
        else {
            foreach (var s in substitution)
            {
                if (!all.Contains(s) && !cc.Contains(s))
                    cc.Add(s);
            }
        }

        return new EmailMessage(message.adressesTo, cc.ToArray());
    }
}