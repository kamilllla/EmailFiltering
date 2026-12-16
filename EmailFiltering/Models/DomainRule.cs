namespace EmailFiltering;
public class DomainRule
{
    public DomainRule(string domain, EmailAddress[] substitution, EmailAddress[] exclusions)
    {
        this.domain = domain;
        this.substitution = substitution;
        this.exclusions = exclusions;
    }

    public string domain { get; }
    public EmailAddress[] substitution { get; }
    public EmailAddress[] exclusions { get; }
}