using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TopLevelStatements1
{
    internal class Journal
    {
        private string _name;
        private string _date;
        private string _description;
        private string _phone;
        private string _email;

        public Journal()
        {
            _name = "None";
            _date = "None";
            _description = "None";
            _phone = "None";
            _email = "None";
        }
        public Journal(string name, string date, string description, string phone, string email)
        {
            _name = name;
            _date = date;
            _description = description;
            _phone = phone;
            _email = email;
        }
        public void setName(string name)
        {
            _name =name;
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
        public void setDate(string date)
        {
            _date = date;
        }
        public string getDate()
        {
            return _date;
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


    }
}
