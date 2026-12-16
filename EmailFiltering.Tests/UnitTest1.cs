 using Xunit;
using EmailFiltering; 
namespace EmailFiltering.Tests;
public class UnitTest1
{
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
 
