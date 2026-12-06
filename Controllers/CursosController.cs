using GestionCursosApi.Models;
using GestionCursosApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCursosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CursoService _cursoService;

        public CursosController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            return Ok(_cursoService.ObtenerTodos());
        }

        [HttpGet("{id:int}")]
        public IActionResult ObtenerPorId(int id)
        {
            var curso = _cursoService.ObtenerPorId(id);
            if (curso == null)
            {
                return NotFound();
            }

            return Ok(curso);
        }

        [HttpPost]
        public IActionResult Agregar([FromBody] Curso nuevoCurso)
        {
            var cursoCreado = _cursoService.Agregar(nuevoCurso);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = cursoCreado.Id }, cursoCreado);
        }

        [HttpPut("{id:int}")]
        public IActionResult Actualizar(int id, [FromBody] Curso cursoActualizado)
        {
            var curso = _cursoService.Actualizar(id, cursoActualizado);
            if (curso == null)
            {
                return NotFound();
            }

            return Ok(curso);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Eliminar(int id)
        {
            if (!_cursoService.Eliminar(id))
            {
                return NotFound();
            }

            return Ok(new { mensaje = "Curso eliminado correctamente" });
        }
    }
}
