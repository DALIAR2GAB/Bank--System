using Banksystem.Data;
using Banksystem.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Banksystem.Repo.bankcard
{
    public class Repobankcard : IRepobankcard
    {
        private readonly AppDbContext _context;
        public Repobankcard(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void updatebankcard(int id, int oldid, int newid, banckcarddto dto)
        {
            var res = _context.bankcards.Include(x => x.customers).FirstOrDefault(x => x.bankcardId == id);

            var res1 = _context.customers.FirstOrDefault(x => x.customerId == oldid);
            var res2 = _context.customers.FirstOrDefault(x => x.customerId == newid);

            if (res == null || res1 == null || res2 == null)
            {
                throw new Exception("not found order or newprodcut or oldproduct");
            }

            res.bankcardExpiryDate=dto.bankcardExpiryDate;
            res.bankcardCardNumber = dto.bankcardCardNumber;
            _context.customers.Remove(res1);
            _context.customers.Add(res2);
            _context.SaveChanges();
        }

        public void updatebankcard2(int id, int oldid, int newid, banckcarddto dto)
        {
            var res = _context.bankcards.FirstOrDefault(x => x.bankcardId == id);
            var res2 = _context.customers.FirstOrDefault(x => x.customerId == newid);

            if (res == null || res2 == null)
            {
                throw new Exception("BankCard or new Customer not found.");
            }

            // تحديث البيانات
            res.bankcardExpiryDate = dto.bankcardExpiryDate;
            res.bankcardCardNumber = dto.bankcardCardNumber;

            // تغيير العلاقة من customer القديم للجديد
            res.customerId = newid;
            _context.SaveChanges();
        }


        public void AddBankcard(banckcarddto dto)
        {
            var res=new Models.bankcard
            {
                bankcardCardNumber=dto.bankcardCardNumber,
                bankcardExpiryDate=dto.bankcardExpiryDate,
                customerId=dto.customerId,
                
            };
            _context.bankcards.Add(res);
        
            _context.SaveChanges();
        }

    }
}
