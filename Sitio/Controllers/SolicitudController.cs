using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using EntidadesCompartidas;
using Logica;

namespace Sitio.Controllers
{
    public class SolicitudController : Controller
    {
       
       
        [HttpGet]
        public ActionResult Agregar()
        {
            try
            {

                List<Libreria> listaLibreria = LogicaLibreria.ListadoLibreria();
                List<Libro> listaLibro = LogicaLibro.ListadoLibro();

               

                if (listaLibreria.Count == 0 || listaLibro.Count == 0)
                    ViewBag.Mensaje = "Para agregar un libro tiene que haber una libreria o libro en el sistema";


                ViewBag.ListaLibreria = new SelectList(listaLibreria, "RUT", "NombreLibreria");
                ViewBag.ListaLibro = new SelectList(listaLibro, "ISBN", "NombreLibro");

            }
            catch (Exception ex)
            {

                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaLibreria = new SelectList(new List<Libreria>(), "RUT", "NombreLibreria");
                ViewBag.ListaLibro = new SelectList(new List<Libro>(), "ISBN", "NombreLibro");

            }
            return View();

        }


        [HttpPost]
        public ActionResult Agregar(Solicitud pSolicitud, string RUTLibrerias, string ISBNLibro)
        {
            try
            {

                pSolicitud.Libreria_Solicitud = LogicaLibreria.BuscarLibreria(RUTLibrerias);
                pSolicitud.Libro_Solicitud = LogicaLibro.BuscarLibro(ISBNLibro);

                pSolicitud.Validar();
                int id = LogicaSolicitud.Agregar(pSolicitud);



                TempData["MensajeSolicitud"] = "La solicitud se ha agregado correctamente con el identificador numero: " + id;
                return RedirectToAction("Agregar"); 
                
            }
            catch (Exception ex)
            {
                ViewBag.ListaLibreria = new SelectList(LogicaLibreria.ListadoLibreria(), "RUT", "NombreLibreria");
                ViewBag.ListaLibro = new SelectList(LogicaLibro.ListadoLibro(), "ISBN", "NombreLibro");
                ViewBag.Mensaje = ex.Message;
            }
            return View();
        }
    }
        
    
}