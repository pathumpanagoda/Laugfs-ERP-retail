using System;
using System.Collections.Generic;
using System.Text;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ITokenRepository
    {
        Token Create(Token token);
        Token Find(string token);
        Token Update(Token token);
    }
}
