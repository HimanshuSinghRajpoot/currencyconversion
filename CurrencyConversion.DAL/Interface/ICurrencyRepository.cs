using CurrencyConversion.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConversion.DAL.Interface
{
    public interface ICurrencyRepository
    {
        Task<IEnumerable<Currency>> GetAll();
        Task<ReferenceCurrency> GetRefCurrency(string code = "");
        Task Add(IEnumerable<Currency> entities);
        Task AddReferenceCurrency(ReferenceCurrency referenceCurrency);

    }
}
