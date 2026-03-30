using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BrinquedosAPI.Data;
using BrinquedosAPI.Models;

namespace BrinquedosAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BrinquedosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BrinquedosController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retorna todos os brinquedos cadastrados.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Brinquedo>), 200)]
        public async Task<ActionResult<IEnumerable<Brinquedo>>> GetAll()
        {
            var brinquedos = await _context.Brinquedos.ToListAsync();
            return Ok(brinquedos);
        }

        /// <summary>
        /// Retorna um brinquedo pelo ID.
        /// </summary>
        /// <param name="id">ID do brinquedo</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Brinquedo), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<Brinquedo>> GetById(int id)
        {
            var brinquedo = await _context.Brinquedos.FindAsync(id);
            if (brinquedo == null)
                return NotFound(new { message = $"Brinquedo com ID {id} não encontrado." });

            return Ok(brinquedo);
        }

        /// <summary>
        /// Cadastra um novo brinquedo.
        /// </summary>
        /// <param name="brinquedo">Dados do brinquedo</param>
        [HttpPost]
        [ProducesResponseType(typeof(Brinquedo), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<Brinquedo>> Create([FromBody] Brinquedo brinquedo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Brinquedos.Add(brinquedo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = brinquedo.Id_brinquedo }, brinquedo);
        }

        /// <summary>
        /// Atualiza os dados de um brinquedo existente.
        /// </summary>
        /// <param name="id">ID do brinquedo a ser atualizado</param>
        /// <param name="brinquedoAtualizado">Novos dados do brinquedo</param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Brinquedo), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<Brinquedo>> Update(int id, [FromBody] Brinquedo brinquedoAtualizado)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var brinquedo = await _context.Brinquedos.FindAsync(id);
            if (brinquedo == null)
                return NotFound(new { message = $"Brinquedo com ID {id} não encontrado." });

            brinquedo.Nome_brinquedo = brinquedoAtualizado.Nome_brinquedo;
            brinquedo.Tipo_brinquedo = brinquedoAtualizado.Tipo_brinquedo;
            brinquedo.Classificacao = brinquedoAtualizado.Classificacao;
            brinquedo.Tamanho = brinquedoAtualizado.Tamanho;
            brinquedo.Preco = brinquedoAtualizado.Preco;

            await _context.SaveChangesAsync();

            return Ok(brinquedo);
        }

        /// <summary>
        /// Remove um brinquedo pelo ID.
        /// </summary>
        /// <param name="id">ID do brinquedo a ser removido</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var brinquedo = await _context.Brinquedos.FindAsync(id);
            if (brinquedo == null)
                return NotFound(new { message = $"Brinquedo com ID {id} não encontrado." });

            _context.Brinquedos.Remove(brinquedo);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Brinquedo '{brinquedo.Nome_brinquedo}' removido com sucesso." });
        }
    }
}
