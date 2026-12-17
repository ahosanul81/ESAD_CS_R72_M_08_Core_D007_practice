using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace ESAD_CS_R72_M_08_Core_D007.Models
{ 
    public class Skill
    {
        public int SkillId { get; set; }
        [Required,StringLength(50),Display(Name = "Skill Name")]
        public string SkillName { get; set; } = string.Empty;

        public virtual ICollection<CandidateSkill> CandidateSkills { get; set; }= new List<CandidateSkill>();

    }
}
