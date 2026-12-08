using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCGenelTekrar.Models;//Veritabanı sınıflarının yolunu gösteriyoruz

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class KategoriController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();

        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(Kategoriler gelenVeri)//nesne sayfadan komple geliyor
        {
            if(ModelState.IsValid)//doğruluğu kontrol ediliyor
            {
                try
                {
                    db.Kategoriler.Add(gelenVeri);//gelen veriyi veritabanına ekle
                    db.SaveChanges();
                    ViewBag.durum = true;
                }
                catch(Exception ex) 
                {
                    ViewBag.durum = false;
                }
            }
            return View(gelenVeri);
        }

        public ActionResult Listele()
        {
            List<Kategoriler> kategoriListesi = db.Kategoriler.ToList();
            return View(kategoriListesi);//Veritabanından çekilen kategorileri view sayfamıza gönderdik.
        }

        public ActionResult Sil(int id)
        {
            //Sil metodu herhangi bir view sayfasına sahip olmayacak !!!
            Kategoriler silinecekKategori = db.Kategoriler.Find(id);
            db.Kategoriler.Remove(silinecekKategori);
            db.SaveChanges();
            //return View();//Kullanamayız çünkü bu metodun view'ı yok

            return RedirectToAction("Listele", "Kategori");//Kategori controller'ın İndex sayfasına yönlendir
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            //Düzenle sayfası açılırken id numarasındaki kategoriyi veri tabanından bul ve sayfaya gönder
            Kategoriler duzenlenecekKategori = db.Kategoriler.Find(id);
            return View(duzenlenecekKategori);
        }
        [HttpPost]
        public ActionResult Duzenle(int id, Kategoriler gelenVeri)
        {
            Kategoriler duzenlenecekKategori = db.Kategoriler.Find(id);
            duzenlenecekKategori.Isim = gelenVeri.Isim;
            duzenlenecekKategori.Durum = gelenVeri.Durum;
            try
            {
                db.SaveChanges();
                ViewBag.durum = true;
            }
            catch
            {
                ViewBag.durum = false;
            }
            return View(gelenVeri);
        }
    }
}