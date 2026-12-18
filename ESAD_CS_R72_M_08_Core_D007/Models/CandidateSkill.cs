using System.ComponentModel.DataAnnotations.Schema;

namespace ESAD_CS_R72_M_08_Core_D007.Models
{
    public class CandidateSkill
    {
        public int CandidateSkillId { get; set; }

        [ForeignKey(nameof(Skill))]
        public int SkillId { get; set; }

        [ForeignKey(nameof(Candidate))]
        public int CandidateId { get; set; }

        //nev
        public virtual Skill? Skill { get; set; }
        public virtual Candidate? Candidate { get; set; }
    }
}
