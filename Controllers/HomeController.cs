using InlämningsUppgiftWebApi.DTOs;
using InlämningsUppgiftWebApi.Models;
using InlämningsUppgiftWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace InlämningsUppgiftWebApi.Controllers
{
    
    
        [ApiController]
        [Route("api/[controller]")]
        public class TournamentsController : ControllerBase
        {
            private readonly ITournamentService _service;

            public TournamentsController(ITournamentService service)
            {
                _service = service;
            }

            [HttpGet]
            public async Task<ActionResult<List<TournamentResponseDTO>>> GetAll([FromQuery] string? search)
            {
                var tournaments = await _service.GetAllAsync(search);

                var response = tournaments.Select(t => new TournamentResponseDTO
                {
                    Id = t.Id,
                    Title = t.Title
                }).ToList();

                return Ok(response);
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<TournamentResponseDTO>> GetById(int id)
            {
                var tournament = await _service.GetByIdAsync(id);

                if (tournament == null)
                    return NotFound();

                return Ok(new TournamentResponseDTO
                {
                    Id = tournament.Id,
                    Title = tournament.Title
                });
            }

            [HttpPost]
            public async Task<ActionResult> Create(TournamentCreateDTO dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var tournament = new Tournament
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    MaxPlayers = dto.MaxPlayers,
                    Date = dto.Date
                };

                var created = await _service.CreateAsync(tournament);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new TournamentResponseDTO
                {
                    Id = created.Id,
                    Title = created.Title
                });
            }

            [HttpPut("{id}")]
            public async Task<ActionResult> Update(int id, TournamentUpdateDTO dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var tournament = new Tournament
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    MaxPlayers = dto.MaxPlayers,
                    Date = dto.Date
                };

                var success = await _service.UpdateAsync(id, tournament);

                if (!success)
                    return NotFound();

                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult> Delete(int id)
            {
                var success = await _service.DeleteAsync(id);

                if (!success)
                    return NotFound();

                return NoContent();
            }
        }
    
}
