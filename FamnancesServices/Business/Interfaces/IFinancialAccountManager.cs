using Famnances.DataCore.Entities;
using FamnancesServices.Models;

namespace FamnancesServices.Business.Interfaces
{
    public interface IFinancialAccountManager
    {
        IEnumerable<FinancialAccount> GetByUserId(Guid userId);
        IEnumerable<FinancialAccount> GetByFinancialAccountType(Guid userId, string financialAccountType);
        IEnumerable<FinancialAccountsModel> GetByPeriod(Guid userId, Guid periodDatesId);
        FinancialAccount Add(FinancialAccount financialAccount);
        FinancialAccount? GetById(Guid userId, Guid id);
    }
}