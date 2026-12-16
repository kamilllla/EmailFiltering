namespace EmailFiltering;
public interface IRuleProvider
{
    DomainRule? GetRule(string domain);
}