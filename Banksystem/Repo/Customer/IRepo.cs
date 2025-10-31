using Banksystem.DTO;

namespace Banksystem.Repo.Customer
{
    public interface IRepo
    {
        public void AddCustomer(customerdto dto);
        public void Addcutomerwothall(customerdto2 dto);
        public List<customerdto3> getbyid(int id);


    }
}
