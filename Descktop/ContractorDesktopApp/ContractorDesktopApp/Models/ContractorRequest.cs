using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractorDesktopApp.Models
{
    public class ContractorRequest
    {
        public string name { get; set; }

        public string inn { get; set; }

        public string kpp { get; set; }

        public string gln { get; set; }

        public Address address { get; set; }

        public BankDetails bank_details { get; set; }

        public string responsible_email { get; set; }

        public string owner { get; set; }

        public List<int> systems { get; set; }
    }
}
