using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcManagment.Data;
using PcManagment.DTOs.Requests;
using PcManagment.DTOs.Responses;
using PcManagment.Models;

namespace PcManagment.Controllers;

    //
    // GET api/pcs
    //

    [Route("api/[controller]")]
    [ApiController]
    public class PcsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PcsController(AppDbContext context) 
        {
            _context = context;
        }
    
    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        var pcs = await _context.PCs
            .Select(pc => new GetPcResponseDTO
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();

        return Ok(pcs); 
    }
    
    //
    // GET api/pcs/{id}
    //
    
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcComponents(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (pc == null)
        {
            return NotFound($"PC with id {id} not found.");
        }
        
        var response = new GetPcByIdResponseDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(c => new PcComponentDTO
            {
                Amount = c.Amount,
                Component = new ComponentDetailDTO
                {
                    Code = c.Component.Code,
                    Name = c.Component.Name,
                    Description = c.Component.Description,
                    Manufacturer = new ManufacturerDTO
                    {
                        Id = c.Component.ComponentManufacturer.Id,
                        Abbreviation = c.Component.ComponentManufacturer.Abbreviation,
                        FullName = c.Component.ComponentManufacturer.FullName,
                        FoundationDate = c.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDTO
                    {
                        Id = c.Component.ComponentType.Id,
                        Abbreviation = c.Component.ComponentType.Abbreviation,
                        Name = c.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };

        return Ok(response);
    }
    
    //
    // POST api/pcs
    //
    
    
    [HttpPost]
    public async Task<IActionResult> AddPc([FromBody] PostPcRequestDTO request)
    {
        
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            Stock = request.Stock,
            
            CreatedAt = request.CreatedAt.ToUniversalTime() 
        };

       
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        
        var response = new GetPcResponseDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        
        return Created($"/api/pcs/{pc.Id}", response);
    }
    
    
    //
    // PUT api/pcs/{id}
    //
    
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PutPcRequestDTO request)
    {
        var pc = await _context.PCs.FindAsync(id);
        
        if (pc == null)
        {
            return NotFound($"PC with id {id} not found.");
        }
        
        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.Stock = request.Stock;
        
        pc.CreatedAt = request.CreatedAt.ToUniversalTime();
        
        await _context.SaveChangesAsync();
        
        var response = new GetPcResponseDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        
        return Ok(response);
    }
    
    
    //
    // DELETE api/pcs/{id}
    //
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        
        if (pc == null)
        {
            return NotFound($"PC with id {id} not found.");
        }
        
        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        
        return NoContent(); 
    }
    
    
}

