using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Controllers
{
    public class AnasayfaController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();
        // GET: Anasayfa
        public ActionResult Index()
        {
            return View(db.Kitaplar.Where(x=> x.Durum == true).ToList());
        }
        public ActionResult Kategori(int? id)
        {
            if (id != null)
            {
                Kategoriler kat = db.Kategoriler.Find(id);
                ViewBag.kategoriAdi = kat.Isim;
                return View(db.Kitaplar.Where(x=> x.KategoriID == id).Where(x => x.Durum == true).ToList());
            }
            return RedirectToAction("Index", "Anasayfa");
        }
    }
}