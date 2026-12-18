using EntidadesCompartidas;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sitio.Controllers
{
    public class EditorialController : Controller
    {
        public ActionResult Listado() //Listado Editorial
        {
            List<Editorial> listaE = new List<Editorial>();

            try
            {
                

                listaE = LogicaEditorial.ListadoEditorial();

                if (listaE.Count == 0)
                    ViewBag.Mensaje = "No hay editoriales para mostrar";

            }
            catch (Exception ex)
            {

                ViewBag.Mensaje = ex.Message;
            }
            return View(listaE);
        }

        //Listado de libros por editorial
        public ActionResult LibrosEditorial(string nombreEditorial = null)
        {
            List<Libro> lista = new List<Libro>();

            try
            {
                if (string.IsNullOrEmpty(nombreEditorial))
                    return RedirectToAction("Listado", "Editorial");

                Editorial unaEd = LogicaEditorial.BuscarEditorial(nombreEditorial);

                if (unaEd == null)
                    throw new Exception("No existe una editorial con ese nombre");

                ViewBag.NombreEditorial = unaEd.NombreEditorial;

                lista = LogicaEditorial.ListadoLibrosPorEditorial(nombreEditorial);

                if (lista.Count == 0)
                    ViewBag.Mensaje = "La editorial seleccionada no cuenta con libros asignados";
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.NombreEditorial = "Desconocida";
            }

            return View(lista);
        }

        //Listado de solicitudes por editorial
        //TERMINAR CONTROLLER
        public ActionResult SolicitudesXEditorial(string nombreEditorial = null)
        {
            List<Solicitud> lista = new List<Solicitud>();
            try
            {
                if (string.IsNullOrEmpty(nombreEditorial))
                    return RedirectToAction("Listado", "Editorial");

                Editorial unaEd = LogicaEditorial.BuscarEditorial(nombreEditorial);

                if (unaEd == null)
                    throw new Exception("No existe una editorial con ese nombre");

                ViewBag.NombreEditorial = unaEd.NombreEditorial;

                lista = LogicaEditorial.ListadoSolicitudesPorEditorial(nombreEditorial); 

                if (lista.Count == 0)
                    ViewBag.Mensaje = "La editorial no cuenta con solicitudes";
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.NombreEditorial = "Desconocida";
            }
            return View(lista);
        }



    }
}