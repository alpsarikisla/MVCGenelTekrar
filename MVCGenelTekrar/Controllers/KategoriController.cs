using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Controllers
{
    public class KategoriController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();
        public ActionResult _KategoriMenu()
        {
            return View(db.Kategoriler.Where(x=> x.Durum == true).ToList());
        }
    }
}