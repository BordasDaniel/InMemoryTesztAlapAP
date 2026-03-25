using Microsoft.AspNetCore.Http;
using InMemoryTesztAlapAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace InMemoryTesztAlapAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalakozoController : ControllerBase
    {
        private readonly Models.FogadooraContext _context;

        public TalakozoController(Models.FogadooraContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                var talakozok = _context.Talalkozos.ToList();
                return Ok(talakozok);
            }
            catch (Exception)
            {
                return BadRequest("Hiba a kérés teljesítése közben.");
            }

        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var talakozo = _context.Talalkozos.Find(id);
                if (talakozo == null)
                {
                    return NotFound("Nincs találkozó ezzel az ID-val.");
                }
                return Ok(talakozo);
            }
            catch (Exception)
            {
                return BadRequest("Hiba a kérés teljesítése közben.");
            }
        }

        [HttpPost("Create")]
        public IActionResult Create([FromBody] Talalkozo talakozo)
        {
            try
            {
                _context.Talalkozos.Add(talakozo);
                _context.SaveChanges();
                return StatusCode(201, "Sikeres rögzítés");
            }
            catch (Exception)
            {
                return BadRequest("Hiba a kérés teljesítése közben.");
            }
        }

        [HttpPut("Update")]
        public IActionResult Update([FromBody] Talalkozo talakozo)
        {
            try
            {
                var existingTalakozo = _context.Talalkozos.Find(talakozo.Id);
                if (existingTalakozo == null)
                {
                    return NotFound("Nincs találkozó ezzel az ID-val.");
                }
                existingTalakozo.Megnevezes = talakozo.Megnevezes;
                _context.SaveChanges();
                return Ok("Sikeres módosítás");
            }
            catch (Exception)
            {
                return BadRequest("Hiba a kérés teljesítése közben.");
            }
        }

        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var talakozo = _context.Talalkozos.Find(id);
                if (talakozo == null)
                {
                    return NotFound("Nincs találkozó ezzel az ID-val.");
                }
                _context.Talalkozos.Remove(talakozo);
                _context.SaveChanges();
                return Ok("Sikeres törlés");
            }
            catch (Exception)
            {
                return BadRequest("Hiba a kérés teljesítése közben.");
            }
        }
    }
}
