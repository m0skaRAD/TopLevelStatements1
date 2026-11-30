using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;

namespace TopLevelStatements1
{
    internal class WebSite
    {
        private string _name;
        private string _url;
        private string _description;
        private string _ip;

        public WebSite()
        {
            _name = "None";
            _url = "None";
            _description = "None";
            _ip = "None";
        }
        public WebSite(string name, string url, string description, string ip)
        {
            _name = name;
            _url = url;
            _description = description;
            _ip = ip;
        }

        public void setName(string name)
        {
            _name = name;
        }
        public string getName()
        {
            return _name;
        }
        public void setUrl(string url)
        {
            _url = url;
        }
        public string getUrl()
        {
            return _url;
        }
        public void setDescription(string description)
        {
            _description = description;
        }
        public string getDescription()
        {
            return _description;
        }
        public void setIp(string ip)
        {
            _ip = ip;
        }
        public string getIp()
        {
            return _ip;
        }
    }
}
