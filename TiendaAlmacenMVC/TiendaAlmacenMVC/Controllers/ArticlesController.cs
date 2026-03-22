using Microsoft.AspNetCore.Mvc;
using TiendaAlmacenMVC.DTOs;
using TiendaAlmacenMVC.Services;

namespace TiendaAlmacenMVC.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticleService _service;

        public ArticlesController(IArticleService service)
        {
            _service = service;
        }

        // GET: Articles (Index - Lista)
        public async Task<IActionResult> Index()
        {
            var articles = await _service.GetAllAsync();
            return View(articles);
        }

        // GET: Articles/Details/5 (Detalles)
        public async Task<IActionResult> Details(int id)
        {
            var article = await _service.GetByIdAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // GET: Articles/Create (Formulario Crear)
        public IActionResult Create() => View();

        // POST: Articles/Create (Guardar Nuevo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArticleDto dto)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Articles/Edit/5 (Formulario Editar)
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _service.GetByIdAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // POST: Articles/Edit/5 (Guardar Edición)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ArticleDto dto)
        {
            if (id != dto.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(id, dto);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }

        // GET: Articles/Delete/5 (Confirmación Eliminar)
        public async Task<IActionResult> Delete(int id)
        {
            var article = await _service.GetByIdAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // POST: Articles/Delete/5 (Eliminar Confirmado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}