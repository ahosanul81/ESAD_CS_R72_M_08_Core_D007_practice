using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESAD_CS_R72_M_08_Core_D007.Models.ViewModels
{
    public class CandidateVM
    {
        public int CandidateId { get; set; }
        [Required, StringLength(50), Display(Name = "Candidate Name")]
        public string CandidateName { get; set; } = string.Empty;
        [Required, Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true), Display(Name = "Date Of Birth")]
        public DateTime DateOfBirth { get; set; }
        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
        public bool Fresher { get; set; }



        public List<Skill>? SkillList { get; set; } = new List<Skill>();
        public List<int>? SkillIds { get; set; }
    }
}
