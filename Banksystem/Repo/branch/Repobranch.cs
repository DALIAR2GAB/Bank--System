using Banksystem.Data;
using Banksystem.DTO;

namespace Banksystem.Repo.branch
{
    public class Repobranch : IRepobranch
    {
        private readonly AppDbContext _context;
        public Repobranch(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void AddBranch(branchdto dto)
        {
            Models.branch add = new Models.branch
            {
                branchLocation = dto.branchLocation,
                branchName = dto.branchName,
                
            };
            _context.branchs.Add(add);
            _context.SaveChanges();
        }

        public List<branchdto2> getall()
        {
            var res = _context.branchs.Select(x => new branchdto2
            {
                branchLocation = x.branchLocation,
                branchName = x.branchName,
                customerdto4 = x.customers.Select(x => new customerdto4
                {
                    customerEmail = x.customerEmail,
                    customerName = x.customerName,
                    customerPhoneNumber = x.customerPhoneNumber,
                     accounts=x.accounts.Select(x=>new acountdto
                     {
                         accountNumber = x.accountNumber,
                         balance = x.balance,
                         customerId = x.customerId,
                     }).ToList(),
                }).ToList(),
            }).ToList();
            return res;
        }

        public bool updatebranch(int id, branchdto dto)
        {
            var res =_context.branchs.FirstOrDefault(x=>x.branchId== id);
            if (res == null)
            {
                return false;
            }
            res.branchLocation = dto.branchLocation;
            res.branchName = dto.branchName;

            _context.branchs.UpdateRange(res);
            _context.SaveChanges();
            return true;
        }


        public bool deletebyid(int id)
        {
            var res= _context.branchs.FirstOrDefault(x => x.branchId == id);
            if (res == null)
            {
                return false;
            }
            _context.branchs.Remove(res);
            _context.SaveChanges();
            return true;
        }
    }
}
