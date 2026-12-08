using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class AnasayfaController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();
        public ActionResult Index()
        {
            List<Kitaplar> son10Kitap = db.Kitaplar.ToList().AsEnumerable().Reverse().Take(10).ToList();

            //Reverse() Veri sılamasını tersine çevirir
            //Take(10) veritabanında kaç veri olursa olsun en üstten  10 tanesini alır

            ViewBag.son10Kitap = son10Kitap;
            ViewBag.kategoriSayi = db.Kategoriler.Count();
            ViewBag.yazarSayi = db.Yazarlar.Count();
            ViewBag.kitapSayi = db.Kitaplar.Count();
            return View();
        }
    }
}