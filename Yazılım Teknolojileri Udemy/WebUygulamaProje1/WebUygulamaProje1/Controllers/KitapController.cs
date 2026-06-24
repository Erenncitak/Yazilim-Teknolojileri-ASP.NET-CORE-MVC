using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebUygulamaProje1.Models;
using WebUygulamaProje1.Utility;

namespace WebUygulamaProje1.Controllers
{
    public class KitapController : Controller
    {
        private readonly IKitapRepository _kitapRepository;
        private readonly IKitapTuruRepository _kitapTuruRepository;
        public readonly IWebHostEnvironment _webHostEnvironment;

        public KitapController(IKitapRepository kitapRepository, IKitapTuruRepository kitapTuruRepository, IWebHostEnvironment webHostEnvironment)
        {
            _kitapRepository = kitapRepository;
            _kitapTuruRepository = kitapTuruRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Roles = "Admin,Ogrenci")]

        public IActionResult Index()
        {
            // List<Kitap> objKitapList = _kitapRepository.GetAll().ToList();
            List<Kitap> objKitapList = _kitapRepository.GetAll(includeProps:"KitapTuru").ToList();
           return View(objKitapList);
        }

        [Authorize(Roles = UserRoles.Role_Admin)]
        public IActionResult EkleGuncelle(int? id)
        {
            //Combobox nesnesine db de bulunan seçenekleri aktarma - Veri çekme işlemi
            IEnumerable<SelectListItem> KitapTuruList = _kitapTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
            ViewBag.KitapTuruList = KitapTuruList;

            if (id == null || id == 0)
            {
                //ekleme
                
                return View();
            }
            else
            {
                // guncelleme
                Kitap? kitapVt = _kitapRepository.Get(u => u.Id == id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
                if (kitapVt == null)
                {
                    return NotFound();
                }
                return View(kitapVt);
            }
        }


        [Authorize(Roles = UserRoles.Role_Admin)]
        [HttpPost]
        public IActionResult EkleGuncelle(Kitap kitap,IFormFile? file)
        {
            // var errors = ModelState.Values.SelectMany(x => x.Errors);

            if (ModelState.IsValid) //KitapTuru classında atama işlemi yapacağımız sütunun gereksinimlerini karşılıyorsa yani Required ve MaxLength(25) ise işlemi gerçekleştir
            {
                    string wwwRootPath = _webHostEnvironment.WebRootPath; // dosya yolunu bulmaya yarar
                    string kitapPath = Path.Combine(wwwRootPath, @"img");

                if(file != null)
                {
                    using (var fileStream = new FileStream(Path.Combine(kitapPath, file.FileName), FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    kitap.ResimUrl = @"\img\" + file.FileName;
                }

                if (kitap.Id == 0)
                {
                    _kitapRepository.Ekle(kitap);
                    TempData["basarili"] = "Yeni Kitap başarıyla oluşturuldu";
                }
                else
                {
                    _kitapRepository.Guncelle(kitap);
                    TempData["basarili"] = "Kitap başarıyla güncellendi";
                }

                _kitapRepository.Kaydet(); //SaveChanges yapılmazsa datalar db ye eklenmez
                return RedirectToAction("Index", "Kitap");
            }
            else // boş bırakılmış veya 25 karakterden fazla ise Ekle.cshtml ekranına yönlendir
            {
                IEnumerable<SelectListItem> KitapTuruList = _kitapTuruRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.Ad,
                    Value = k.Id.ToString()
                });
                ViewBag.KitapTuruList = KitapTuruList;
                return View(kitap);
            }
        }

        /*
        public IActionResult Guncelle(int? id) // ? koyulmazsa null değer döndürdüğünde program çöker yani girilen id değeri int veya null olabilir
        {
            if(id == null || id==0)
            {
                return NotFound();
            }
            Kitap? kitapVt = _kitapRepository.Get(u=>u.Id==id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
            if(kitapVt == null)
            {
                return NotFound();
            }
            return View(kitapVt);
        }
        */

        //[HttpPost]
        //public IActionResult Guncelle(Kitap kitap)
        //{
        //    if (ModelState.IsValid) //KitapTuru classında atama işlemi yapacağımız sütunun gereksinimlerini karşılıyorsa yani Required ve MaxLength(25) ise işlemi gerçekleştir
        //    {
        //        _kitapRepository.Guncelle(kitap);
        //        _kitapRepository.Kaydet(); //SaveChanges yapılmazsa datalar db ye eklenmez
        //        TempData["basarili"] = "Yeni Kitap başarıyla güncellendi";
        //        return RedirectToAction("Index", "Kitap");
        //    }
        //    else // boş bırakılmış veya 25 karakterden fazla ise Ekle.cshtml ekranına yönlendir
        //    {
        //        return View();
        //    }
        //}


        // GET ACTION
        [Authorize(Roles = UserRoles.Role_Admin)]
        public IActionResult Sil(int? id) // ? koyulmazsa null değer döndürdüğünde program çöker yani girilen id değeri int veya null olabilir
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Kitap? kitapVt = _kitapRepository.Get(u=>u.Id==id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
            if (kitapVt == null)
            {
                return NotFound();
            }
            return View(kitapVt);
        }



        // SET ACTION 
        [Authorize(Roles = UserRoles.Role_Admin)]
        [HttpPost , ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            Kitap? kitap = _kitapRepository.Get(u => u.Id == id);
            if(kitap == null)
            {
                return NotFound();
            }
            else
            {
                _kitapRepository.Sil(kitap);
                _kitapRepository.Kaydet();
                TempData["basarili"] = "Kayıt Silme işlemi başarılı";
                return RedirectToAction("Index", "Kitap");
            }
        }
    }
}
