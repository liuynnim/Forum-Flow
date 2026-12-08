using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ForumFlow.Application.Common.Utils;

public static class SlugHelper
{
    public static string GenerateSlug(string phrase, bool appendRandomSuffix = true)
    {
        string str = phrase.ToLowerInvariant().Replace("đ", "d");
        str = str.Normalize(NormalizationForm.FormD);

        var sb = new StringBuilder();
        foreach (char c in str)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        str = sb.ToString().Normalize(NormalizationForm.FormC);
        str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
        str = Regex.Replace(str, @"\s+", "-").Trim('-');
        str = Regex.Replace(str, @"-+", "-");

        if (appendRandomSuffix)
        {
            string suffix = Guid.NewGuid().ToString("N")[..6];
            return $"{str}-{suffix}";
        }

        return str;
    }
}
