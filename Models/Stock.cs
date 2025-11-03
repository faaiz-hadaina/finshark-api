using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace finshark_api.Models
{
    public class Stock
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public string CompanyName { get; set; }
        public decimal Price { get; set; }
        public decimal Change { get; set; }
    }
}