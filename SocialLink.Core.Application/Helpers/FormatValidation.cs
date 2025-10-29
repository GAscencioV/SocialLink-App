using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Helpers
{
    public static class FormatValidation
    {
        public static bool IsValidYoutubeUrl(string url)
        {
            var regex = new Regex(@"^(https?:\/\/)?(www\.)?(youtube\.com|youtu\.be)\/(watch\?v=|embed\/)?([a-zA-Z0-9_-]{11})([^\s]*)?$");
            return regex.IsMatch(url);
        }
    }
}
