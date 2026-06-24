using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUygulamaProje1.Models;
using WebUygulamaProje1.Utility;

namespace WebUygulamaProje1.Controllers
{
    [Authorize(Roles =UserRoles.Role_Admin)]
    public class KitapTuruController : Controller
    {
        private readonly IKitapTuruRepository _kitapTuruRepository;

        public KitapTuruController(IKitapTuruRepository context)
        {
            _kitapTuruRepository = context;
        }

        public IActionResult Index()
        {
            List<KitapTuru> objKitapTuruList = _kitapTuruRepository.GetAll().ToList();
            return View(objKitapTuruList);
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(KitapTuru kitapTuru)
        {
            if (ModelState.IsValid) //KitapTuru classında atama işlemi yapacağımız sütunun gereksinimlerini karşılıyorsa yani Required ve MaxLength(25) ise işlemi gerçekleştir
            {
                _kitapTuruRepository.Ekle(kitapTuru);
                _kitapTuruRepository.Kaydet(); //SaveChanges yapılmazsa datalar db ye eklenmez
                TempData["basarili"] = "Yeni Kitap başarıyla oluşturuldu";
                return RedirectToAction("Index", "KitapTuru");
            }
            else // boş bırakılmış veya 25 karakterden fazla ise Ekle.cshtml ekranına yönlendir
            {
                return View();
            }
        }


        public IActionResult Guncelle(int? id) // ? koyulmazsa null değer döndürdüğünde program çöker yani girilen id değeri int veya null olabilir
        {
            if(id == null || id==0)
            {
                return NotFound();
            }
            KitapTuru? kitapTuruVt = _kitapTuruRepository.Get(u=>u.Id==id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
            if(kitapTuruVt == null)
            {
                return NotFound();
            }
            return View(kitapTuruVt);
        }

        [HttpPost]
        public IActionResult Guncelle(KitapTuru kitapTuru)
        {
            if (ModelState.IsValid) //KitapTuru classında atama işlemi yapacağımız sütunun gereksinimlerini karşılıyorsa yani Required ve MaxLength(25) ise işlemi gerçekleştir
            {
                _kitapTuruRepository.Guncelle(kitapTuru);
                _kitapTuruRepository.Kaydet(); //SaveChanges yapılmazsa datalar db ye eklenmez
                TempData["basarili"] = "Yeni Kitap başarıyla güncellendi";
                return RedirectToAction("Index", "KitapTuru");
            }
            else // boş bırakılmış veya 25 karakterden fazla ise Ekle.cshtml ekranına yönlendir
            {
                return View();
            }
        }

        // GET ACTION
        public IActionResult Sil(int? id) // ? koyulmazsa null değer döndürdüğünde program çöker yani girilen id değeri int veya null olabilir
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            KitapTuru? kitapTuruVt = _kitapTuruRepository.Get(u=>u.Id==id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
            if (kitapTuruVt == null)
            {
                return NotFound();
            }
            return View(kitapTuruVt);
        }

        // SET ACTION 
        [HttpPost , ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            KitapTuru? kitapTuru = _kitapTuruRepository.Get(u => u.Id == id);
            if(kitapTuru == null)
            {
                return NotFound();
            }
            else
            {
                _kitapTuruRepository.Sil(kitapTuru);
                _kitapTuruRepository.Kaydet();
                TempData["basarili"] = "Kayıt Silme işlemi başarılı";
                return RedirectToAction("Index", "KitapTuru");
            }
        }
    }
}
