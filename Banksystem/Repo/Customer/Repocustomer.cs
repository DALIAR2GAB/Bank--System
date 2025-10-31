using Banksystem.Data;
using Banksystem.DTO;
using Banksystem.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Banksystem.Repo.Customer
{
    public class Repocustomer : IRepo
    {
        private readonly AppDbContext _context;
        public Repocustomer(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void AddCustomer(customerdto dto)
        {
            customer add = new customer
            {
                customerEmail = dto.customerEmail,
                customerName = dto.customerName,
                customerPhoneNumber = dto.customerPhoneNumber,


            };
            _context.customers.Add(add);
            _context.SaveChanges();
        }

        public void Addcutomerwothall(customerdto2 dto)
        {
            customer add2 = new customer
            {
                customerEmail = dto.customerEmail,
                customerName = dto.customerName,
                customerPhoneNumber = dto.customerPhoneNumber,
                bankcards = new Models.bankcard
                {
                    bankcardCardNumber = dto.bankcards.bankcardCardNumber,
                    bankcardExpiryDate = dto.bankcards.bankcardExpiryDate,
                },
                branchs = dto.branchs.Select(x => new Models.branch
                {
                    branchLocation = x.branchLocation,
                    branchName = x.branchName,

                }).ToList(),
                accounts = dto.accounts.Select(x => new account
                {
                    accountNumber = x.accountNumber,
                    balance = x.balance,
                    customerId = x.customerId,

                }).ToList(),
            };
            _context.customers.Add(add2);
            _context.SaveChanges();
        }


        public List<customerdto3> getbyid(int id)
        {
            var res = _context.customers.Where(x => x.customerId == id).Select(x => new customerdto3
            {
                customerEmail = x.customerEmail,
                customerName = x.customerName,
                customerPhoneNumber = x.customerPhoneNumber,
                bankcards = new banckcarddto
                {
                    bankcardCardNumber = x.bankcards.bankcardCardNumber,
                    bankcardExpiryDate = x.bankcards.bankcardExpiryDate,
                },
                branchs = x.branchs.Select(x => new branchdto
                {
                    branchLocation=x.branchLocation,
                    branchName=x.branchName,
                }).ToList(),

            }).ToList();

            if (res == null)
            {
                return null;
            }

            return res;
        }
    }
}
