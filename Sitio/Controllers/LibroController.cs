using EntidadesCompartidas;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sitio.Controllers
{
    public class LibroController : Controller
    {
        [HttpGet]
        public ActionResult Agregar()
        {
            try
            {
                List<Autor> listaAutores = LogicaAutor.ListadoAutores();
                List<Editorial> listaEditoriales = LogicaEditorial.ListadoEditorial(); 

                if (listaAutores.Count == 0 || listaEditoriales.Count == 0)
                    ViewBag.Mensaje = "Para agregar un libro tiene que haber un autor o editorial en el sistema";


                ViewBag.ListaAutores = new SelectList(listaAutores, "CodigoInternoAutor", "NombreAutor");
                ViewBag.ListaEditoriales = new SelectList(listaEditoriales, "NombreEditorial", "NombreEditorial");

            }
            catch (Exception ex)
            {

                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaAutores = new SelectList(new List<Autor>(), "CodigoInternoAutor", "NombreAutor");
                ViewBag.ListaEditoriales = new SelectList(new List<Editorial>(), "NombreEditorial", "NombreEditorial");

            }
            return View();
            
        }



        [HttpPost]

        public ActionResult Agregar(Libro pLibro, string codigoInternoAutor, string nombreEditorial)
        {
            try
            {

                pLibro.Aut = LogicaAutor.BuscarAutor(codigoInternoAutor);
                pLibro.Edi = LogicaEditorial.BuscarEditorial(nombreEditorial);

                pLibro.Validar();

                LogicaLibro.Agregar(pLibro);


                TempData["MensajeAgregarLibro"] = "El libro " + pLibro.NombreLibro + " se ha agregado correctamente";


                return RedirectToAction("Agregar");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaAutores = new SelectList(LogicaAutor.ListadoAutores(), "CodigoInternoAutor", "NombreAutor");
                ViewBag.ListaEditoriales = new SelectList(LogicaEditorial.ListadoEditorial(), "NombreEditorial", "NombreEditorial");

            }

            return View(pLibro);
        }



    }
}