using System.Text;
using System.Text.RegularExpressions;

namespace TanrininEli.Core.Identifiers
{
    /// <summary>
    /// Kanonik veri kimliklerini (item_*, enemy_*, quest_*, obj_*, loot_*) dogrular.
    /// </summary>
    public static class CanonicalIdValidator
    {
        private static readonly Regex CanonicalPattern = new Regex("^[a-z][a-z0-9_]*$", RegexOptions.Compiled);

        public static bool IsValid(string id, string requiredPrefix = null)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            if (!CanonicalPattern.IsMatch(id))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(requiredPrefix) && !id.StartsWith(requiredPrefix))
            {
                return false;
            }

            return true;
        }

        public static string Normalize(string rawId)
        {
            if (string.IsNullOrWhiteSpace(rawId))
            {
                return string.Empty;
            }

            string trimmed = rawId.Trim().ToLowerInvariant();
            var sb = new StringBuilder(trimmed.Length);
            bool lastWasUnderscore = false;

            foreach (char c in trimmed)
            {
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    sb.Append(c);
                    lastWasUnderscore = false;
                }
                else if ((c == '_' || c == '-' || c == ' ') && !lastWasUnderscore && sb.Length > 0)
                {
                    sb.Append('_');
                    lastWasUnderscore = true;
                }
            }

            return sb.ToString().TrimEnd('_');
        }
    }
}
