 using Xunit;
using EmailFiltering; 
namespace EmailFiltering.Tests;
public class UnitTest1
{
    //  public void AddSubstitution( )
    // {
    //     var draft = new EmailMessage();
    //     draft.adressesTo="q.qweshnikov@batut.com; w.petrov@alfa.com;";
    //     draft.cC="f.patit@buisness.com";
    //     var result = draft.CreateFilteredMessage();
    //     var expectedMessage=new EmailMessage();
    //     expectedMessage.adressesTo="q.qweshnikov@batut.com; w.petrov@alfa.com;";
    //     epectedMessage.cC="f.patit@buisness.com; _v.vladislavovich@alfa.com";
    //     Assert.Equal(expectedMessage.cC, result.cC);
    // }
    

    [Theory]
    [InlineData("q.qweshnikov@batut.com")]
    [InlineData("s.sergeev@alfa.com")]
    public void TryParse_CorrectEmailAddress(string input){
        var result= EmailAddress.TryParse(input, out var correctEmail);

        Assert.True(result);
        Assert.NotNull(correctEmail);
    }
    
    [Theory]
     [InlineData("q.qweshn ikov@batut.com")]
    [InlineData("@alfa.com")]
    public void TryParse_WithIncorrectEmailAddress(string input){
        var result= EmailAddress.TryParse(input, out var  incorrectEmail);
        Assert.Null(incorrectEmail);
        Assert.False(result);
    }
}
 
