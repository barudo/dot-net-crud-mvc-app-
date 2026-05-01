using Microsoft.AspNetCore.Mvc;
using PayTableCrudMvcApp.Models;
using PayTableCrudMvcApp.Repositories;

namespace PayTableCrudMvcApp.Controllers;

public class PayTablesController : Controller
{
    private readonly IPayTableRepository _repository;

    public PayTablesController(IPayTableRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var rows = await _repository.GetAllAsync();
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var row = await _repository.GetByIdAsync(id);

        if (row is null)
        {
            return NotFound();
        }

        return View(row);
    }

    public IActionResult Create()
    {
        return View(new PayTable
        {
            StartDate = DateTime.Today,
            EndDate = new DateTime(4712, 12, 31)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PayTable payTable)
    {
        if (!ModelState.IsValid)
        {
            return View(payTable);
        }

        var id = await _repository.CreateAsync(payTable);
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var row = await _repository.GetByIdAsync(id);

        if (row is null)
        {
            return NotFound();
        }

        return View(row);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PayTable payTable)
    {
        if (id != payTable.PayTableId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(payTable);
        }

        var updated = await _repository.UpdateAsync(payTable);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var row = await _repository.GetByIdAsync(id);

        if (row is null)
        {
            return NotFound();
        }

        return View(row);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
