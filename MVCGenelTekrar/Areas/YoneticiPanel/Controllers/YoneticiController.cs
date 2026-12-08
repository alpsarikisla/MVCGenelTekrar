using MVCGenelTekrar.Areas.YoneticiPanel.Data;
using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class YoneticiController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();

        [HttpGet]
        public ActionResult GirisYap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GirisYap(YoneticiGirisVeriTasiyicisi girisBilgileri)
        {
            if(ModelState.IsValid)
            {
                Yoneticiler yonetici = db.Yoneticiler.FirstOrDefault(x => x.Mail == girisBilgileri.Mail && x.Sifre == girisBilgileri.Sifre);
                if (yonetici != null) 
                {
                    Session["yonetici"] = yonetici;
                    return RedirectToAction("Index", "Anasayfa");
                    //Session .net içerisinde çok önemli yere sahiptir.
                    //1 giriş yapan kişi bilgisini oturum süresince saklar
                    //2 browser kapandığında otomatik olarak session yok olur.
                    //3 tüm modern sistemlerde oturum Session ile yönetilir.
                }
                else
                {
                    ViewBag.mesaj = "Yönetici bilgileri hatalı";
                }
            }
            return View(girisBilgileri);
        }

        public ActionResult CikisYap()
        {
            Session["yonetici"] = null;
            return RedirectToAction("GirisYap", "Yonetici");
        }
    }
}