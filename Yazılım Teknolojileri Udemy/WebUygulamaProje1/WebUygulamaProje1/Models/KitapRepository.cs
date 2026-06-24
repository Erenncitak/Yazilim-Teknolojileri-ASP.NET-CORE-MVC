using System.Linq.Expressions;
using WebUygulamaProje1.Utility;

namespace WebUygulamaProje1.Models
{
    public class KitapRepository : Repository<Kitap>, IKitapRepository
    {
        private UygulamaDbContext _uygulamaDbContext;
        public KitapRepository(UygulamaDbContext uygulamaDbContext) : base(uygulamaDbContext)
        {
            _uygulamaDbContext= uygulamaDbContext;
        }

        void IKitapRepository.Guncelle(Kitap kitap)
        {
            _uygulamaDbContext.Update(kitap);
        }

        void IKitapRepository.Kaydet()
        {
            _uygulamaDbContext.SaveChanges();
        }
    }
}
