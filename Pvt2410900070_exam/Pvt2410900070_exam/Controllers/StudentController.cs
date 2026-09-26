using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pvt2410900070_exam.Data;
using Pvt2410900070_exam.Models;

namespace Pvt2410900070_exam.Controllers;

public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Student/Manage
    // Mục "Quản lý sinh viên" trên Layout mở cùng trang CRUD.
    public IActionResult Manage()
    {
        return RedirectToAction(nameof(Index));
    }

    // GET: Student
    public async Task<IActionResult> Index()
    {
        var students = await _context.PvtStudents
            .OrderBy(s => s.Id)
            .AsNoTracking()
            .ToListAsync();

        return View(students);
    }

    // GET: Student/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.PvtStudents
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (student == null) return NotFound();

        return View(student);
    }

    // GET: Student/Create
    public IActionResult Create() => View();

    // POST: Student/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PvtName,PvtGender,PvtBirthDay,PvtEmail,PvtPhone,PvtActive")] PvtStudent student)
    {
        if (!ModelState.IsValid) return View(student);

        _context.Add(student);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm sinh viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Student/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.PvtStudents.FindAsync(id);
        if (student == null) return NotFound();

        return View(student);
    }

    // POST: Student/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,PvtName,PvtGender,PvtBirthDay,PvtEmail,PvtPhone,PvtActive")] PvtStudent student)
    {
        if (id != student.Id) return NotFound();

        if (!ModelState.IsValid) return View(student);

        try
        {
            _context.Update(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật sinh viên thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StudentExists(student.Id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Student/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.PvtStudents
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (student == null) return NotFound();

        return View(student);
    }

    // POST: Student/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.PvtStudents.FindAsync(id);
        if (student != null)
        {
            _context.PvtStudents.Remove(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa sinh viên thành công.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool StudentExists(int id) => _context.PvtStudents.Any(e => e.Id == id);
}
