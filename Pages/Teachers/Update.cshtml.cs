using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Teachers;

[BindProperties]
public class UpdateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<teachers> _passwordHasher;
    public teachers Teachers { get; set; } = new();
    public string? NewPassword { get; set; }

    public UpdateModel(AppDbContext db, IPasswordHasher<teachers> passwordHasher)
    { _db = db; _passwordHasher = passwordHasher; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var teacher = await _db.teachers.AsNoTracking().FirstOrDefaultAsync(t => t.te_id == id);
        if (teacher is null) return NotFound();
        teacher.te_password = string.Empty; // Never send a stored hash to the browser.
        Teachers = teacher;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Teachers.te_password = string.Empty; // Never bind or trust a password hash from the client.
        if (!ModelState.IsValid) return Page();
        var current = await _db.teachers.FirstOrDefaultAsync(t => t.te_id == id);
        if (current is null) return NotFound();

        current.te_name = Teachers.te_name;
        current.te_position_id = Teachers.te_position_id;
        current.te_department_id = Teachers.te_department_id;
        current.te_grade_level_id = Teachers.te_grade_level_id;
        current.te_section_id = Teachers.te_section_id;
        current.te_contact = Teachers.te_contact;
        current.te_address = Teachers.te_address;
        current.te_username = Teachers.te_username;
        if (!string.IsNullOrWhiteSpace(NewPassword))
            current.te_password = _passwordHasher.HashPassword(current, NewPassword);

        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
