using ConsultorioDb.Data;
using ConsultorioDb.Models;
using ConsultorioDb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConsultorioDb.Controllers;

public class PacientesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PacientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalPacientes = await _context.Pacientes.CountAsync();
        var pacientes = await _context.Pacientes.ToListAsync();
        return View(pacientes);
    }

    public IActionResult Create()
    {
        return View(new PacienteCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PacienteCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var paciente = new Paciente
        {
            Nombre = vm.Nombre.Trim(),
            Telefono = vm.Telefono.Trim()
        };

        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
