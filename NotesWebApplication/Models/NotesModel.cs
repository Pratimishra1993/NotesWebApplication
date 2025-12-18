using NotesWebApplication.NotesCommon;
using System.ComponentModel.DataAnnotations;

namespace NotesWebApplication.Models
{
    public class NotesModel
    {
        [Key]
        public int NoteId { get; set; }

        [Required]
        public string Notes { get; set; } = string.Empty;

        public GlobalEnums.NotePriority Priority { get; set; } = GlobalEnums.NotePriority.Medium;

        public DateTime CraetedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }


    }
}