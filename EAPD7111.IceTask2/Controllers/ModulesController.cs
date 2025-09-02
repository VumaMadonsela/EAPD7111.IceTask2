using Microsoft.AspNetCore.Mvc;
using EAPD7111.IceTask2.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ModulesApp.Controllers
{
    public class ModulesController : Controller
    {
        // Static list to store modules (temporary in-memory storage)
        private static List<Module> modules = new List<Module>();

        // GET: List all modules
        public ActionResult Index()
        {
            return View(modules);
        }

        // GET: Add module form
        public ActionResult Create()
        {
            return View();
        }

        // POST: Save module
        [HttpPost]
        public ActionResult Create(Module module)
        {
            if (ModelState.IsValid)
            {
                module.Id = modules.Count + 1; // auto-generate ID
                modules.Add(module);
                return RedirectToAction("Index");
            }
            return View(module);
        }
    }
}
