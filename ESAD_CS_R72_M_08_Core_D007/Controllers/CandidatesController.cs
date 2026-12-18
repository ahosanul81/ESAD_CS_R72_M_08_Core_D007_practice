using ESAD_CS_R72_M_08_Core_D007.Models;
using ESAD_CS_R72_M_08_Core_D007.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESAD_CS_R72_M_08_Core_D007.Controllers
{
    public class CandidatesController : Controller
    {
        private readonly CandidateDbContext db;
        private readonly IWebHostEnvironment _env;
        public CandidatesController(CandidateDbContext db, IWebHostEnvironment _env)
        {
            this.db = db;
            this._env = _env;
        }
        public IActionResult Index()
        {
            var result = db.Candidates.Include(c => c.CandidateSkills).ThenInclude(s => s.Skill).ToList();
            return View(result);
        }
        public IActionResult Create()
        {
            var skills = db.Skills.ToList();
            return View(new CandidateVM
            {
                SkillList = skills
            });
        }

        // POST : /Candidates/Create
        [HttpPost]
        public async Task<IActionResult> Create(CandidateVM cvm)
        {
            if (!ModelState.IsValid)
            {
                return View(cvm);
            }

            Candidate c = new Candidate()
            {
                CandidateName = cvm.CandidateName,
                DateOfBirth = cvm.DateOfBirth,
                Fresher = cvm.Fresher,
                Phone = cvm.Phone,
                
            };

            if (cvm?.SkillIds?.Count > 0)
            {
                foreach (int i in cvm.SkillIds)
                {
                    c.CandidateSkills.Add(new CandidateSkill
                    {
                        Candidate = c,
                        SkillId = i,
                    });
                        
                }
            }
            if (cvm?.ImageFile != null)
            {
                string wwwroot = _env.WebRootPath;
                string folder = "Images";

                string fileName = DateTime.Now.Ticks.ToString() + Path.GetFileName(cvm.ImageFile.FileName);
                string filePath = Path.Combine(wwwroot,folder, fileName);
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    await cvm.ImageFile.CopyToAsync(fs);
                    c.Image = "/"+ folder + "/" + fileName;
                    fs.Close();
                }
            }

            db.Candidates.Add(c);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
