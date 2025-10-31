using Banksystem.Data;
using Banksystem.DTO;
using Banksystem.Models;

namespace Banksystem.Repo.Account
{
    public class Repoaccount : IRepoaccount
    {
        private readonly AppDbContext _context;

        public Repoaccount(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void AddAccount(acountdto dto)
        {
            account add = new account
            {
                accountNumber = dto.accountNumber,
                customerId = dto.customerId,
                balance = dto.balance,
                
            };
            _context.accounts.Add(add);
            _context.SaveChanges();
        }
    }
}
