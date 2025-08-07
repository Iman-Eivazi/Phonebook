using System.Data;

namespace Contacts.Interfaces
{
    internal interface IContact
    {
        // Get all contacts and show only it's first name and phone number
        DataTable GetAllContacts();

        DataTable GetSelectedContact(int Id);

        DataTable SearchedContact(string parameter);

        bool DeleteSelectedContact(int id);

        bool AddNewContact(string firstName, string lastName, string number, string nickName, string email, byte[] photo, string groups, string isFavourite, string note);

        bool UpdateContact(int id, string firstName, string lastName, string number, string nickName, string email, byte[] photo, string groups, string isFavourite, string note);
    }
}
