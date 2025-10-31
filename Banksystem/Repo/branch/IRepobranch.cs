using Banksystem.DTO;

namespace Banksystem.Repo.branch
{
    public interface IRepobranch
    {
        public void AddBranch(branchdto dto);
        public List<branchdto2> getall();
        public bool updatebranch(int id, branchdto dto);
        public bool deletebyid(int id);


    }
}
