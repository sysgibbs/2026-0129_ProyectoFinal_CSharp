using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CineMVC.Controllers
{
    [Authorize(Roles = "Admin,Cajero")]
    public class FuncionesController : Controller
    {
        private readonly IFuncionService _funcionService;
        private readonly IPeliculaService _peliculaService;
        private readonly ISalaService _salaService;

        public FuncionesController(IFuncionService funcionService, IPeliculaService peliculaService, ISalaService salaService)
        {
            _funcionService = funcionService;
            _peliculaService = peliculaService;
            _salaService = salaService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _funcionService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var funcion = await _funcionService.GetByIdAsync(id.Value);
            if (funcion == null) return NotFound();
            return View(funcion);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var viewModel = new FuncionFormViewModel
            {
                PeliculasDisponibles = await ObtenerPeliculasAsync(),
                SalasDisponibles = await ObtenerSalasAsync(),
                FechaHora = DateTime.Now.AddDays(1)
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FuncionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.PeliculasDisponibles = await ObtenerPeliculasAsync();
                model.SalasDisponibles = await ObtenerSalasAsync();
                return View(model);
            }

            try
            {
                var funcion = new Funcion
                {
                    PeliculaId = model.PeliculaId,
                    SalaId = model.SalaId,
                    FechaHora = model.FechaHora,
                    PrecioBase = model.PrecioBase,
                    Activa = model.Activa
                };
                await _funcionService.CreateAsync(funcion);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.PeliculasDisponibles = await ObtenerPeliculasAsync();
                model.SalasDisponibles = await ObtenerSalasAsync();
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var funcion = await _funcionService.GetByIdAsync(id.Value);
            if (funcion == null) return NotFound();

            var viewModel = new FuncionFormViewModel
            {
                Id = funcion.Id,
                PeliculaId = funcion.PeliculaId,
                SalaId = funcion.SalaId,
                FechaHora = funcion.FechaHora,
                PrecioBase = funcion.PrecioBase,
                Activa = funcion.Activa,
                PeliculasDisponibles = await ObtenerPeliculasAsync(),
                SalasDisponibles = await ObtenerSalasAsync()
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FuncionFormViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                model.PeliculasDisponibles = await ObtenerPeliculasAsync();
                model.SalasDisponibles = await ObtenerSalasAsync();
                return View(model);
            }

            try
            {
              
                var funcion = new Funcion
                {
                    Id = model.Id,
                    PeliculaId = model.PeliculaId,
                    SalaId = model.SalaId,
                    FechaHora = model.FechaHora,
                    PrecioBase = model.PrecioBase,
                    Activa = model.Activa
                };

                await _funcionService.UpdateAsync(funcion);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
               
                ModelState.AddModelError("", ex.Message);
                model.PeliculasDisponibles = await ObtenerPeliculasAsync();
                model.SalasDisponibles = await ObtenerSalasAsync();
                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var funcion = await _funcionService.GetByIdAsync(id.Value);
            if (funcion == null) return NotFound();
            return View(funcion);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _funcionService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerPeliculasAsync()
        {
            var peliculas = await _peliculaService.GetAllAsync();
            return peliculas.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Titulo });
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerSalasAsync()
        {
            var salas = await _salaService.GetAllAsync();
            return salas.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Nombre });
        }
    }
}