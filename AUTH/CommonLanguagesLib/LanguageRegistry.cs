using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonLanguagesLib
{
    public sealed class LanguageInfo
    {
        public string IsoCode { get; set; } = string.Empty;  // "ru", "en", "fr", etc.
        public string Name { get; set; } = string.Empty;
        public string NativeName { get; set; } = string.Empty;
        public string[] Countries { get; set; } = Array.Empty<string>();  // ISO country codes
        public string Family { get; set; } = string.Empty;  // "slavic", "germanic", "romance", "asian", etc.
    }

    public static class LanguageRegistry
    {
        private static readonly Dictionary<string, LanguageInfo> _languages = new(StringComparer.OrdinalIgnoreCase)
        {
            // Славянские языки
            ["ru"] = new() { IsoCode = "ru", Name = "Russian", NativeName = "Русский", Countries = new[] { "RU", "BY", "KZ" }, Family = "slavic" },
            ["uk"] = new() { IsoCode = "uk", Name = "Ukrainian", NativeName = "Українська", Countries = new[] { "UA" }, Family = "slavic" },
            ["pl"] = new() { IsoCode = "pl", Name = "Polish", NativeName = "Polski", Countries = new[] { "PL" }, Family = "slavic" },
            ["cs"] = new() { IsoCode = "cs", Name = "Czech", NativeName = "Čeština", Countries = new[] { "CZ" }, Family = "slavic" },
            ["sk"] = new() { IsoCode = "sk", Name = "Slovak", NativeName = "Slovenčina", Countries = new[] { "SK" }, Family = "slavic" },
            ["bg"] = new() { IsoCode = "bg", Name = "Bulgarian", NativeName = "Български", Countries = new[] { "BG" }, Family = "slavic" },
            ["sr"] = new() { IsoCode = "sr", Name = "Serbian", NativeName = "Српски", Countries = new[] { "RS", "BA" }, Family = "slavic" },
            ["hr"] = new() { IsoCode = "hr", Name = "Croatian", NativeName = "Hrvatski", Countries = new[] { "HR" }, Family = "slavic" },
            
            // Германские языки
            ["en"] = new() { IsoCode = "en", Name = "English", NativeName = "English", Countries = new[] { "US", "GB", "CA", "AU", "NZ", "IE" }, Family = "germanic" },
            ["de"] = new() { IsoCode = "de", Name = "German", NativeName = "Deutsch", Countries = new[] { "DE", "AT", "CH" }, Family = "germanic" },
            ["nl"] = new() { IsoCode = "nl", Name = "Dutch", NativeName = "Nederlands", Countries = new[] { "NL", "BE" }, Family = "germanic" },
            ["sv"] = new() { IsoCode = "sv", Name = "Swedish", NativeName = "Svenska", Countries = new[] { "SE" }, Family = "germanic" },
            ["no"] = new() { IsoCode = "no", Name = "Norwegian", NativeName = "Norsk", Countries = new[] { "NO" }, Family = "germanic" },
            ["da"] = new() { IsoCode = "da", Name = "Danish", NativeName = "Dansk", Countries = new[] { "DK" }, Family = "germanic" },
            
            // Романские языки
            ["fr"] = new() { IsoCode = "fr", Name = "French", NativeName = "Français", Countries = new[] { "FR", "BE", "CH", "CA" }, Family = "romance" },
            ["es"] = new() { IsoCode = "es", Name = "Spanish", NativeName = "Español", Countries = new[] { "ES", "MX", "AR", "CO", "PE", "VE", "CL" }, Family = "romance" },
            ["it"] = new() { IsoCode = "it", Name = "Italian", NativeName = "Italiano", Countries = new[] { "IT", "CH" }, Family = "romance" },
            ["pt"] = new() { IsoCode = "pt", Name = "Portuguese", NativeName = "Português", Countries = new[] { "PT", "BR" }, Family = "romance" },
            ["ro"] = new() { IsoCode = "ro", Name = "Romanian", NativeName = "Română", Countries = new[] { "RO", "MD" }, Family = "romance" },
            ["ca"] = new() { IsoCode = "ca", Name = "Catalan", NativeName = "Català", Countries = new[] { "ES", "AD" }, Family = "romance" },
            
            // Азиатские языки
            ["zh"] = new() { IsoCode = "zh", Name = "Chinese", NativeName = "中文", Countries = new[] { "CN", "TW", "HK", "SG" }, Family = "asian" },
            ["ja"] = new() { IsoCode = "ja", Name = "Japanese", NativeName = "日本語", Countries = new[] { "JP" }, Family = "asian" },
            ["ko"] = new() { IsoCode = "ko", Name = "Korean", NativeName = "한국어", Countries = new[] { "KR", "KP" }, Family = "asian" },
            ["th"] = new() { IsoCode = "th", Name = "Thai", NativeName = "ไทย", Countries = new[] { "TH" }, Family = "asian" },
            ["vi"] = new() { IsoCode = "vi", Name = "Vietnamese", NativeName = "Tiếng Việt", Countries = new[] { "VN" }, Family = "asian" },
            ["hi"] = new() { IsoCode = "hi", Name = "Hindi", NativeName = "हिन्दी", Countries = new[] { "IN" }, Family = "asian" },
            ["id"] = new() { IsoCode = "id", Name = "Indonesian", NativeName = "Bahasa Indonesia", Countries = new[] { "ID" }, Family = "asian" },
            
            // Тюркские языки
            ["tr"] = new() { IsoCode = "tr", Name = "Turkish", NativeName = "Türkçe", Countries = new[] { "TR" }, Family = "turkic" },
            ["az"] = new() { IsoCode = "az", Name = "Azerbaijani", NativeName = "Azərbaycan", Countries = new[] { "AZ" }, Family = "turkic" },
            ["kk"] = new() { IsoCode = "kk", Name = "Kazakh", NativeName = "Қазақша", Countries = new[] { "KZ" }, Family = "turkic" },
            ["uz"] = new() { IsoCode = "uz", Name = "Uzbek", NativeName = "Oʻzbek", Countries = new[] { "UZ" }, Family = "turkic" },
            
            // Семитские языки
            ["ar"] = new() { IsoCode = "ar", Name = "Arabic", NativeName = "العربية", Countries = new[] { "SA", "EG", "AE", "SY", "IQ", "JO", "LB" }, Family = "semitic" },
            ["he"] = new() { IsoCode = "he", Name = "Hebrew", NativeName = "עברית", Countries = new[] { "IL" }, Family = "semitic" },
            
            // Другие
            ["el"] = new() { IsoCode = "el", Name = "Greek", NativeName = "Ελληνικά", Countries = new[] { "GR", "CY" }, Family = "hellenic" },
            ["fi"] = new() { IsoCode = "fi", Name = "Finnish", NativeName = "Suomi", Countries = new[] { "FI" }, Family = "uralic" },
            ["hu"] = new() { IsoCode = "hu", Name = "Hungarian", NativeName = "Magyar", Countries = new[] { "HU" }, Family = "uralic" },
            ["et"] = new() { IsoCode = "et", Name = "Estonian", NativeName = "Eesti", Countries = new[] { "EE" }, Family = "uralic" },
            ["lv"] = new() { IsoCode = "lv", Name = "Latvian", NativeName = "Latviešu", Countries = new[] { "LV" }, Family = "baltic" },
            ["lt"] = new() { IsoCode = "lt", Name = "Lithuanian", NativeName = "Lietuvių", Countries = new[] { "LT" }, Family = "baltic" },
            ["ka"] = new() { IsoCode = "ka", Name = "Georgian", NativeName = "ქართული", Countries = new[] { "GE" }, Family = "kartvelian" },
            ["hy"] = new() { IsoCode = "hy", Name = "Armenian", NativeName = "Հայերեն", Countries = new[] { "AM" }, Family = "indo-european" },
            ["fa"] = new() { IsoCode = "fa", Name = "Persian", NativeName = "فارسی", Countries = new[] { "IR", "AF" }, Family = "indo-european" }
        };

        public static IReadOnlyDictionary<string, LanguageInfo> All => _languages;

        public static LanguageInfo? GetByCode(string isoCode)
        {
            if (string.IsNullOrWhiteSpace(isoCode)) return null;
            _languages.TryGetValue(isoCode.Trim().ToLowerInvariant(), out var info);
            return info;
        }

        public static string GetSupportedLanguagesList()
        {
            var grouped = _languages.Values
                .GroupBy(l => l.Family)
                .OrderBy(g => g.Key);

            var lines = new List<string>();
            foreach (var group in grouped)
            {
                var langs = string.Join(", ", group.Select(l => $"{l.IsoCode} ({l.Name})"));
                lines.Add($"- {group.Key}: {langs}");
            }
            return string.Join("\n", lines);
        }

        public static bool IsValidCode(string isoCode)
        {
            if (string.IsNullOrWhiteSpace(isoCode)) return false;
            return _languages.ContainsKey(isoCode.Trim().ToLowerInvariant());
        }

        public static string NormalizeCode(string isoCode)
        {
            if (string.IsNullOrWhiteSpace(isoCode)) return "en";
            var normalized = isoCode.Trim().ToLowerInvariant();
            return IsValidCode(normalized) ? normalized : "en";
        }
    }
}