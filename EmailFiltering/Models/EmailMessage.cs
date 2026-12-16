
namespace EmailFiltering;
public class EmailMessage {
public EmailAddress[] adressesTo {get;}
public EmailAddress[] cC {get;}

public  EmailMessage (EmailAddress[] adressesTo, EmailAddress[] cC) {
    this.adressesTo=adressesTo;
    this.cC=cC;
}

}
