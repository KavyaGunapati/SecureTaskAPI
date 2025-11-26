using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecureTaskAPI.Interfaces.IServices
{
    public interface ITokenService
    {
        string GenerateToken(string userName, string role);
    }
}
