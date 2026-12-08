using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class YazarController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();

        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(Yazarlar yazar)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Yazarlar.Add(yazar);
                    db.SaveChanges();
                    ViewBag.durum = true;

                }
                catch
                {
                    ViewBag.durum = false;
                }
            }
            return View(yazar);
        }

        public ActionResult Listele()
        {
            List<Yazarlar> yazarListesi = db.Yazarlar.ToList();
            return View(yazarListesi);
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            Yazarlar yazar = db.Yazarlar.Find(id);
            return View(yazar);
        }
        [HttpPost]
        public ActionResult Duzenle(Yazarlar yazar)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(yazar).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    ViewBag.durum = true;
                }
                catch
                {
                    ViewBag.durum = false;
                }
            }
            return View(yazar);
        }
        public ActionResult Sil(int id)
        {
            Yazarlar yazar = db.Yazarlar.Find(id);
            db.Yazarlar.Remove(yazar);
            db.SaveChanges();
            return RedirectToAction("Listele", "Yazar");
        }
    }
}