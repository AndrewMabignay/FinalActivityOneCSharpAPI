using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FinalActivityOne.Models
{
    public class Model
    {
        public class Book
        {
            public int id { get; set; }
            public int book_id { get; set; }
            public string name { get; set; }
            public string description { get; set; }
        }
    }
}