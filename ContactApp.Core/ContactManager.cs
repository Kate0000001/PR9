using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ContactApp
{

    public class ContactManager
    {
        
        public List<Contact> Contacts { get; private set; }

        public ContactManager()
        {
            Contacts = new List<Contact>();
        }

        public bool AddContact(string name, string phone)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Имя и телефон не могут быть пустыми.");
            }

            if (Contacts.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            Contacts.Add(new Contact(name, phone));
            return true;
        }

        public bool RemoveContact(string name)
        {
            var contact = Contacts.FirstOrDefault(c =>
                c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (contact != null)
            {
                Contacts.Remove(contact);
                return true;
            }

            return false;
        }

        public Contact FindContact(string name)
        {
            return Contacts.FirstOrDefault(c =>
                c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<Contact> SearchContacts(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<Contact>();
            }

            var result = new List<Contact>();
            foreach (var contact in Contacts)
            {
                if (contact.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(contact);
                }
            }
            return result;
        }

        public void ClearAll()
        {
            Contacts.Clear();
        }


        
    }
}
