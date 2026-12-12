using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Teachers;

[BindProperties]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<teachers> _passwordHasher;
    public teachers Teachers { get; set; } = new();
    public string? NewPassword { get; set; }

    public CreateModel(AppDbContext db, IPasswordHasher<teachers> passwordHasher)
    { _db = db; _passwordHasher = passwordHasher; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        Teachers.te_password = string.Empty; // The password is supplied separately and hashed below.
        if (string.IsNullOrWhiteSpace(NewPassword))
            ModelState.AddModelError(nameof(NewPassword), "A password is required.");
        if (!ModelState.IsValid) return Page();

        Teachers.te_password = _passwordHasher.HashPassword(Teachers, NewPassword);
        await _db.teachers.AddAsync(Teachers);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
