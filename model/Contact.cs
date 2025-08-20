using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace agenda_contact_project.model
{
    public class Contact
    {
        public string Name { get; private set; }
        public string NumberPhone { get; private set; }
        public string Email { get; private set; }

        public Contact(string name, string numberPhone, string email)
        {
            Name = name;
            NumberPhone = numberPhone;
            Email = email;
        }

        public void showDetails()
        {
            Console.WriteLine($"Name: {Name} | Number Phone: {NumberPhone} | E-mail: {Email}");
        }
    }
}