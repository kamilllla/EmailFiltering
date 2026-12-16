using System.Text.RegularExpressions;

namespace EmailFiltering;
public sealed record EmailAddress {
private static Regex regexName = new Regex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);
public string value {get;}
public string domain
{
    get { return value.Substring(value.IndexOf('@') + 1); }
}
private EmailAddress (string value){
    this.value=value;
}
public static bool TryParse (string? enterString, out EmailAddress? resultEmailAddress) {
     resultEmailAddress=null;
     if (string.IsNullOrWhiteSpace(enterString))
        return false;
     var normalized = enterString.Trim().ToLowerInvariant();
     if (regexName.IsMatch(normalized)) {
        resultEmailAddress=new EmailAddress(normalized);
        return true;
     }
     resultEmailAddress=null;
     return false;
}

}