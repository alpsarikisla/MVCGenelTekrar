using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Controllers
{
    public class KitapController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();
        //int? nullable int demektir. normalde integer null veri almaz default değeri sıfırdır
        public ActionResult Detay(int? id)
        {
            if(id != null)
            {
                Kitaplar kitap = db.Kitaplar.Find(id);
                if (kitap != null)
                {
                    return View(kitap);
                }
            }
            
            return RedirectToAction("Index","Anasayfa");
        }
    }
}