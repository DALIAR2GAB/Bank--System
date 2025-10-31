using Banksystem.DTO;

namespace Banksystem.Repo.bankcard
{
    public interface IRepobankcard
    {
        public void AddBankcard(banckcarddto dto);

        public void updatebankcard(int id, int oldid, int newid, banckcarddto dto);
        public void updatebankcard2(int id, int oldid, int newid, banckcarddto dto);

    }
}
