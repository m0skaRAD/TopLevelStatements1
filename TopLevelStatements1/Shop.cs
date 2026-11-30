using System;
using System.Collections.Generic;
using System.Text;

namespace TopLevelStatements1
{
    internal class Shop
    {
        private string _name;
        private string _adress;
        private string _description;
        private string _phone;
        private string _email;

        public Shop()
        {
            _name = "None";
            _adress = "None";
            _description = "None";
            _phone = "None";
            _email = "None";
        }
        public Shop(string name, string adress, string description, string phone, string email)
        {
            _name = name;
            _adress = adress;
            _description = description;
            _phone = phone;
            _email = email;
        }

        public void setPhone(string phone)
        {
            _phone = phone;
        }
        public string getPhone()
        {
            return _phone;
        }
        public void setEmail(string email)
        {
            _email = email;
        }
        public string getEmail()
        {
            return _email;
        }
        public void setName(string name)
        {
            _name = name;
        }
        public string getName()
        {
            return _name;
        }
        public void setDescription(string description)
        {
            _description = description;
        }
        public string getDescription()
        {
            return _description;
        }
        public void setAdress(string adress)
        {
            _adress = adress;
        }
        public string getAdress()
        {
            return _adress;
        }
    }
}
