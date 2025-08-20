using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace agenda_contact_project.model
{
    public class AgendaSystem
    {
        private List<Contact> contactsSystem = new List<Contact>();

        public void AddContact(Contact contact)
        {
            contactsSystem.Add(contact);
        }

        public Contact? GetContactByPhoneOrName(string phoneOrName)
        {
            foreach (var contact in contactsSystem)
            {
                if (ContactExist(phoneOrName))
                {
                    return contact;
                }
            }

            return null;

        }

        public void GetContactsAll()
        {
            if (contactsSystem.Count == 0)
            {
                Console.WriteLine("List is Empty");
            }

            foreach (var contact in contactsSystem!)
            {
                contact.showDetails();
            }
        }

        public List<Contact> GetAllContactByNameOrPhone(string nameOrPhone)
        {
            var contacts = new List<Contact>();

            foreach (var contact in contactsSystem)
            {
                if (contact.Name.Contains(nameOrPhone) || contact.NumberPhone.Contains(nameOrPhone))
                {
                    contacts.Add(contact);
                }
            }

            return contacts;
        }

        public void DeleteContactByNameOrPhone(string nameOrPhone)
        {
            if (!ContactExist(nameOrPhone))
            {
                Console.WriteLine("Contact Not Exist!");
            }
            var contact = GetContactByPhoneOrName(nameOrPhone);
            contactsSystem.Remove(contact!);

        }

        public bool ContactExist(string nameOrPhone)
        {
            foreach (var contact in contactsSystem)
            {
                if (contact.Name.Equals(nameOrPhone) || contact.NumberPhone.Equals(nameOrPhone))
                {
                    return true;
                }
            }

            return false;
        }



    }
}