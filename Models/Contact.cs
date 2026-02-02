namespace ClaykhoeEnt.Models
{
    public class Contact 
    {
        public Contact(string fullName, string emailAddress, string phone, string subject, string clientMessage)
        {
            this.FullName = fullName;
            this.EmailAddress = emailAddress;
            this.Phone = phone;
            this.Subject = subject;
            this.ClientMessage = clientMessage;
        }

        public Contact(){}

        public string FullName {get;set;} = null;
        public string EmailAddress {get;set;} = null;
        public string Phone {get;set;} = null;
        public string Subject {get;set;} = null;
        public string ClientMessage {get;set;} = null;
    }
}