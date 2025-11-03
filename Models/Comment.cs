using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace finshark_api.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int StockId { get; set; }
        public string Author { get; set; }
        public string Content { get; set; }
    }
}