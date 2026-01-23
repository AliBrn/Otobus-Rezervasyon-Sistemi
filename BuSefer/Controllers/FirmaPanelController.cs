using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BuSefer.Controllers
{
    
    public class FirmaPanelController : Controller
    {
        
        BuSeferEntities db = new BuSeferEntities();

      
        public ActionResult Index()
        {
            // İlk Karşılamada direk  OTOBUS KLASÖRÜNÜN index atar
            return RedirectToAction("Index", "Otobus");
        }
    }
}