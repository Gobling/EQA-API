using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EqaApi.Models.Eqa
{
    public class Assessor
    {

        public string Id { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Landline { get; set; }
        public string Mobile { get; set; }

    }
}