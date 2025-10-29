using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Commons.Error
{
    public class GenericError
    {
        public static BaseError NotFound(string? entity = "Entity") => new BaseError("NotFound", $"{entity} not found with the Id provided.");
        public static BaseError FailedToDelete(string? entity = "Entity") => new BaseError("FailedToDelete", $"An error occurred deleting the {entity}.");
        public static BaseError FailedToUpdate(string? entity = "Entity") => new BaseError("FailedToUpdate", $"An error occurred updating the {entity}.");
    }
}
