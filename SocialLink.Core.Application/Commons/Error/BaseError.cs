using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Commons.Error
{
    public sealed record class BaseError(string Code, string? Description = null);
}
