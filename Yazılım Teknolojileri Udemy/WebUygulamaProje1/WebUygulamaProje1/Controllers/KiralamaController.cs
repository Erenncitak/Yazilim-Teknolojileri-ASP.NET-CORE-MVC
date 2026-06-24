using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebUygulamaProje1.Models;
using WebUygulamaProje1.Utility;

namespace WebUygulamaProje1.Controllers
{
    [Authorize(Roles=UserRoles.Role_Admin)]
    public class KiralamaController : Controller
    {
        private readonly IKiralamaRepository _kiralamaRepository;
        private readonly IKitapRepository _kitapRepository;
        public readonly IWebHostEnvironment _webHostEnvironment;

        public KiralamaController(IKiralamaRepository kiralamaRepository,IKitapRepository kitapRepository, IWebHostEnvironment webHostEnvironment)
        {
            _kiralamaRepository = kiralamaRepository;
            _kitapRepository = kitapRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            // List<Kiralama> objKiralamaList = _kiralamaRepository.GetAll().ToList();
            List<Kiralama> objKiralamaList = _kiralamaRepository.GetAll(includeProps:"Kitap").ToList();
           return View(objKiralamaList);
        }

        public IActionResult EkleGuncelle(int? id)
        {
            //Combobox nesnesine db de bulunan seçenekleri aktarma - Veri çekme işlemi
            IEnumerable<SelectListItem> KitapList = _kitapRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.KitapAdi,
                    Value = k.Id.ToString()
                });
            ViewBag.KitapList = KitapList;

            if (id == null || id == 0)
            {
                //ekleme
                
                return View();
            }
            else
            {
                // guncelleme
                Kiralama? kiralamaVt = _kiralamaRepository.Get(u => u.Id == id); // girilen id ye sahip değerleri bul ve kiralamaVt değişkeninde tut
                if (kiralamaVt == null)
                {
                    return NotFound();
                }
                return View(kiralamaVt);
            }
        }

        [HttpPost]
        public IActionResult EkleGuncelle(Kiralama kiralama)
        {
            // var errors = ModelState.Values.SelectMany(x => x.Errors);

            if (ModelState.IsValid) //KitapTuru classında atama işlemi yapacağımız sütunun gereksinimlerini karşılıyorsa yani Required ve MaxLength(25) ise işlemi gerçekleştir
            {
                if (kiralama.Id == 0)
                {
                    _kiralamaRepository.Ekle(kiralama);
                    TempData["basarili"] = "Kiralama kaydı başarıyla oluşturuldu";
                }
                else
                {
                    _kiralamaRepository.Guncelle(kiralama);
                    TempData["basarili"] = "Kiralama kayıt güncelleme başarılı";
                }

                _kiralamaRepository.Kaydet(); //SaveChanges yapılmazsa datalar db ye eklenmez
                return RedirectToAction("Index", "Kiralama");
            }
            else // boş bırakılmış veya 25 karakterden fazla ise Ekle.cshtml ekranına yönlendir
            {
                IEnumerable<SelectListItem> KitapList = _kitapRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.KitapAdi,
                    Value = k.Id.ToString()
                });
                ViewBag.KitapList = KitapList;
                return View(kiralama);
            }
        }

        // GET ACTION
        public IActionResult Sil(int? id) // ? koyulmazsa null değer döndürdüğünde program çöker yani girilen id değeri int veya null olabilir
        {
            IEnumerable<SelectListItem> KitapList = _kitapRepository.GetAll()
                .Select(k => new SelectListItem
                {
                    Text = k.KitapAdi,
                    Value = k.Id.ToString()
                });
            ViewBag.KitapList = KitapList;

            if (id == null || id == 0)
            {
                return NotFound();
            }
            Kiralama? kiralamaVt = _kiralamaRepository.Get(u=>u.Id==id); // girilen id ye sahip değerleri bul ve kitapTuruVt değişkeninde tut
            if (kiralamaVt== null)
            {
                return NotFound();
            }
            return View(kiralamaVt);
        }

        // SET ACTION 
        [HttpPost , ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            Kiralama? kiralama = _kiralamaRepository.Get(u => u.Id == id);
            if(kiralama == null)
            {
                return NotFound();
            }
            else
            {
                _kiralamaRepository.Sil(kiralama);
                _kiralamaRepository.Kaydet();
                TempData["basarili"] = "Kayıt Silme işlemi başarılı";
                return RedirectToAction("Index", "Kiralama");
            }
        }
    }
}
