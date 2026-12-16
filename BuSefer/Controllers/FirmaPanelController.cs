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

      
        // Eski /FirmaPanel adresi: kullanıcıyı rolüne uygun panele yönlendirir.
        public ActionResult Index()
        {
            // Eski giriş adresi: rolüne göre doğru panele yönlendir
            if (Session["Rol"] as string == "Personel" || Session["Rol"] as string == "Yazihane")
                return RedirectToAction("Index", "PersonelPanel");
            return RedirectToAction("Index", "FirmaYetkili");
        }
    }
}