using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using finshark_api.Data;
using finshark_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace finshark_api.Controllers
{
    [Route("api/stocks")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var stocks = _context.Stocks.ToList();
            return Ok(stocks);
        }


        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var stock = _context.Stocks.Find(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock);
        }
        
        [HttpPost]
        public IActionResult Create([FromBody] Stock stock)
        {
            if (stock == null)
            {
                return BadRequest();
            }

            _context.Stocks.Add(stock);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = stock.Id }, stock);
        }
    }
}