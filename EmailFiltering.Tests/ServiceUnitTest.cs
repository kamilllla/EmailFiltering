using EmailFiltering;
using Xunit;

namespace EmailFiltering.Tests;

public class CcSubstitutionServiceTests
{
    private readonly CcSubstitutionService _service;

    public CcSubstitutionServiceTests()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "rules.json");
        _service = new CcSubstitutionService(new JsonRuleProvider(path));
    }

    [Theory]
    // примеры из ТЗ
    [InlineData("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com", "f.patit@buisness.com; v.vladislavovich@alfa.com")]
    [InlineData("t.kogni@acl.com", "i.ivanov@tbank.ru", "i.ivanov@tbank.ru")]
    [InlineData("t.kogni@acl.com; i.ivanov@tbank.ru", "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru", "e.gras@tbank.ru")]
    [InlineData("z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com")]
    // подстановка
    [InlineData("k.test@vtb.ru", "", "a.aleksandrov@vtb.ru")]
    [InlineData("t.kogni@tbank.ru; k.test@vtb.ru", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru; a.aleksandrov@vtb.ru")]
    // исключения
    [InlineData("s.sergeev@alfa.com", "", "")]
    [InlineData("w.petrov@alfa.com", "a.andreev@alfa.com; v.vladislavovich@alfa.com", "a.andreev@alfa.com")]
    [InlineData("i.ivanov@tbank.ru; k.test@vtb.ru", "", "")]
    [InlineData("i.ivanov@tbank.ru; k.test@vtb.ru", "a.aleksandrov@vtb.ru", "")]
    // дубликаты
    [InlineData("w.petrov@alfa.com", "v.vladislavovich@alfa.com", "v.vladislavovich@alfa.com")]
    [InlineData("w.petrov@alfa.com; v.vladislavovich@alfa.com", "", "")]
    // граничные случаи
    [InlineData("  W.Petrov@Alfa.com ", "", "v.vladislavovich@alfa.com")]
    [InlineData("", "", "")]
    public void Process_ReturnsExpectedCc(string to, string cc, string expectedCc)
    {
        var message = new EmailMessage(
            AddressListParser.Parse(to),
            AddressListParser.Parse(cc));

        var result = _service.Process(message);

        var actual = result.cC.Select(a => a.value).OrderBy(x => x);
        var expected = AddressListParser.Parse(expectedCc).Select(a => a.value).OrderBy(x => x);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Process_DoesNotChangeTo()
    {
        var to = AddressListParser.Parse("w.petrov@alfa.com; i.ivanov@tbank.ru");
        var message = new EmailMessage(to, AddressListParser.Parse(""));

        var result = _service.Process(message);

        Assert.Equal(to, result.adressesTo);
    }
}