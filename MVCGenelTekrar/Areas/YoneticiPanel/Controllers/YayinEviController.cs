using MVCGenelTekrar.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCGenelTekrar.Areas.YoneticiPanel.Controllers
{
    public class YayinEviController : Controller
    {
        HogwardsTicaretDBEntities db = new HogwardsTicaretDBEntities();
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(YayinEvleri yayinevi, HttpPostedFileBase EklenecekResim)
        {
            //View dan eklenen resim HttpPostedFileBase olarak gelir
            if(ModelState.IsValid)
            {
                try
                {
                    if(EklenecekResim != null)//Resim eklenmiş ise
                    {
                        //FileInfo Eklenen dosya hakkındaki tüm bilgileri içerir
                        FileInfo fi = new FileInfo(EklenecekResim.FileName);
                        string uzanti = fi.Extension;//dosya uzantısın ayırdık (.jpg)(.jpeg)(.png)
                        //Dosya uzantısı sadece resim dosyaları olmalı. öteki türlü .exe . ini. dll gibi zararlı olabilecek dosyalar eklenebilir
                        if(uzanti == ".jpg" || uzanti == ".png"|| uzanti == ".jpeg")
                        {
                            string isim = Guid.NewGuid().ToString();
                            string tamisim = isim + uzanti;

                            //Artık Dosyayı sunucuya upload etme zamanı
                            EklenecekResim.SaveAs(Server.MapPath("~/IcerikResimleri/" + tamisim));
                            yayinevi.Logo = tamisim;
                            db.YayinEvleri.Add(yayinevi);
                            db.SaveChanges();
                            ViewBag.durum = true;
                        }
                        else
                        {
                            ViewBag.durum = false;
                            ViewBag.mesaj = "Resim dosya formatı kabul edilmedi";
                        }
                        
                    }
                }
                catch(Exception ex)
                {
                    ViewBag.durum = false;
                    ViewBag.mesaj = "Bir Hata Oluştu";
                }
            }
            return View();
        }
    }
}