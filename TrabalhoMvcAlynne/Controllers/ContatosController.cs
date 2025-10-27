using Microsoft.AspNetCore.Mvc;
using TrabalhoMvcAlynne.Models;

namespace TrabalhoMvcAlynne.Controllers
{
    public class ContatosController : Controller
    {
        // Lista estática simulando um banco de dados
        private static List<Contato> contatos = new List<Contato>();
        private static int proximoId = 1;

        public IActionResult Index()
        {
            return View(contatos);
        }

        public IActionResult Details(int id)
        {
            var contato = contatos.FirstOrDefault(c => c.Id == id);
            if (contato == null) return NotFound();
            return View(contato);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Contato contato)
        {
            if (ModelState.IsValid)
            {
                contato.Id = proximoId++;
                contatos.Add(contato);
                return RedirectToAction(nameof(Index));
            }
            return View(contato);
        }

        public IActionResult Edit(int id)
        {
            var contato = contatos.FirstOrDefault(c => c.Id == id);
            if (contato == null) return NotFound();
            return View(contato);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Contato contato)
        {
            var existente = contatos.FirstOrDefault(c => c.Id == id);
            if (existente == null) return NotFound();

            if (ModelState.IsValid)
            {
                existente.Nome = contato.Nome;
                existente.Telefone = contato.Telefone;
                existente.Email = contato.Email;
                return RedirectToAction(nameof(Index));
            }
            return View(contato);
        }

        public IActionResult Delete(int id)
        {
            var contato = contatos.FirstOrDefault(c => c.Id == id);
            if (contato == null) return NotFound();
            return View(contato);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var contato = contatos.FirstOrDefault(c => c.Id == id);
            if (contato != null)
                contatos.Remove(contato);
            return RedirectToAction(nameof(Index));
        }
    }
}