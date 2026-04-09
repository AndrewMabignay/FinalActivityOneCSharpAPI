using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace FinalActivityOne.Classes
{
    public class Config
    {
        public string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;
        }
    }
}