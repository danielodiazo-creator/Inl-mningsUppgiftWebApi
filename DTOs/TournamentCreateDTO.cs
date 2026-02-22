using System.ComponentModel.DataAnnotations;

namespace InlämningsUppgiftWebApi.DTOs
{
    public class TournamentCreateDTO
    {

        [Required]
        [MinLength(3)]
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int MaxPlayers { get; set; }

        [FutureDate]
        public DateTime Date { get; set; }


    }
}
