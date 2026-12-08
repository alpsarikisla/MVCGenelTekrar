using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class KitapController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();

        public ActionResult Listele()
        {
            List<Kitaplar> KayitliKitaplar = db.Kitaplar.ToList();
            return View(KayitliKitaplar);
        }

        [HttpGet]
        public ActionResult Ekle()
        {
            ViewBag.KategoriID = new SelectList(db.Kategoriler.Where(x => x.Durum == true), "ID", "Isim");
            ViewBag.YayineviID = new SelectList(db.YayinEvleri, "ID", "Isim");

            var yazarListesi = db.Yazarlar.Select(x => new { ID = x.ID, IsimSoyisim = x.Isim + " " + x.Soyisim });
            //var türü geçici olarak list oluşturmak için kullanıldı. ayrı bir sınıf oluşturmamıza gerek kalmadı

            ViewBag.YazarID = new SelectList(yazarListesi, "ID", "IsimSoyisim");
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(Kitaplar model, HttpPostedFileBase kitapResmi)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    model.EklemeTarihi = DateTime.Now;
                    if(kitapResmi != null)
                    {
                        FileInfo fi = new FileInfo(kitapResmi.FileName);
                        string uzanti = fi.Extension;
                        string isim = Guid.NewGuid().ToString();
                        string tamisim = isim + uzanti;
                        kitapResmi.SaveAs(Server.MapPath("~/IcerikResimleri/" + tamisim));
                        model.KitapResmi = tamisim;
                    }
                    else
                    {
                        model.KitapResmi = "none.jpg";
                    }
                    db.Kitaplar.Add(model);
                    db.SaveChanges();
                    ViewBag.durum = true;
                }
                catch
                {
                    ViewBag.durum = false;
                }
            }
            ViewBag.KategoriID = new SelectList(db.Kategoriler.Where(x => x.Durum == true), "ID", "Isim");
            ViewBag.YayineviID = new SelectList(db.YayinEvleri, "ID", "Isim");

            var yazarListesi = db.Yazarlar.Select(x => new { ID = x.ID, IsimSoyisim = x.Isim + " " + x.Soyisim });
            //var türü geçici olarak list oluşturmak için kullanıldı. ayrı bir sınıf oluşturmamıza gerek kalmadı

            ViewBag.YazarID = new SelectList(yazarListesi, "ID", "IsimSoyisim");
            return View(model);
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            Kitaplar kitap = db.Kitaplar.Find(id);
            ViewBag.KategoriID = new SelectList(db.Kategoriler.Where(x => x.Durum == true), "ID", "Isim", kitap.KategoriID);
            ViewBag.YayineviID = new SelectList(db.YayinEvleri, "ID", "Isim", kitap.YayinEviID);

            var yazarListesi = db.Yazarlar.Select(x => new { ID = x.ID, IsimSoyisim = x.Isim + " " + x.Soyisim });
            ViewBag.YazarID = new SelectList(yazarListesi, "ID", "IsimSoyisim", kitap.YazarID);
            return View(kitap);
        }
        [HttpPost]
        public ActionResult Duzenle(Kitaplar model, HttpPostedFileBase kitapResmi)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    if(kitapResmi!= null)
                    {
                        FileInfo fi = new FileInfo(kitapResmi.FileName);
                        string uzanti = fi.Extension;
                        string isim = Guid.NewGuid().ToString();
                        string tamisim = isim + uzanti;
                        kitapResmi.SaveAs(Server.MapPath("~/IcerikResimleri/" + tamisim));
                        model.KitapResmi = tamisim;
                    }
                    //Düzenleme işleminde resim boş bırakılabilir bu sebeple else yazmıyoruz. eğer yazarsak gereksiz yere resim silinir
                    db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    ViewBag.durum = true;
                }
                catch
                {
                    ViewBag.durum = false;
                }
            }
            ViewBag.KategoriID = new SelectList(db.Kategoriler.Where(x => x.Durum == true), "ID", "Isim", model.KategoriID);
            ViewBag.YayineviID = new SelectList(db.YayinEvleri, "ID", "Isim", model.YayinEviID);

            var yazarListesi = db.Yazarlar.Select(x => new { ID = x.ID, IsimSoyisim = x.Isim + " " + x.Soyisim });
            ViewBag.YazarID = new SelectList(yazarListesi, "ID", "IsimSoyisim", model.YazarID);
            return View(model);
        }
        public ActionResult Sil(int id)
        {
            Kitaplar k = db.Kitaplar.Find(id);
            db.Kitaplar.Remove(k);
            db.SaveChanges();
            return RedirectToAction("Listele", "Kitap");
        }
    }
}