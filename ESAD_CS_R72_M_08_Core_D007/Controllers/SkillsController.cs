
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAD_CS_R72_M_08_Core_D007.Models;

public class SkillsController : Controller
{
    private readonly CandidateDbContext _context;

    public SkillsController(CandidateDbContext context)
    {
        _context = context;
    }

    // GET: SKILLS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Skills.ToListAsync());
    }

    // GET: SKILLS/Details/5
    public async Task<IActionResult> Details(int? skillid)
    {
        if (skillid == null)
        {
            return NotFound();
        }

        var skill = await _context.Skills
            .FirstOrDefaultAsync(m => m.SkillId == skillid);
        if (skill == null)
        {
            return NotFound();
        }

        return View(skill);
    }

    // GET: SKILLS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SKILLS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SkillId,SkillName,CandidateSkills")] Skill skill)
    {
        if (ModelState.IsValid)
        {
            _context.Add(skill);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(skill);
    }

    // GET: SKILLS/Edit/5
    public async Task<IActionResult> Edit(int? skillid)
    {
        if (skillid == null)
        {
            return NotFound();
        }

        var skill = await _context.Skills.FindAsync(skillid);
        if (skill == null)
        {
            return NotFound();
        }
        return View(skill);
    }

    // POST: SKILLS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? skillid, [Bind("SkillId,SkillName,CandidateSkills")] Skill skill)
    {
        if (skillid != skill.SkillId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(skill);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SkillExists(skill.SkillId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(skill);
    }

    // GET: SKILLS/Delete/5
    public async Task<IActionResult> Delete(int? skillid)
    {
        if (skillid == null)
        {
            return NotFound();
        }

        var skill = await _context.Skills
            .FirstOrDefaultAsync(m => m.SkillId == skillid);
        if (skill == null)
        {
            return NotFound();
        }

        return View(skill);
    }

    // POST: SKILLS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? skillid)
    {
        var skill = await _context.Skills.FindAsync(skillid);
        if (skill != null)
        {
            _context.Skills.Remove(skill);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SkillExists(int? skillid)
    {
        return _context.Skills.Any(e => e.SkillId == skillid);
    }
}
