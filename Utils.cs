using System;
using System.Collections.Generic;
using MelonLoader;
using UnityEngine;

namespace LocalizeLib
{
    /// <summary>The languages the game ships with. The numbers match the indexer order of <see cref="LocalString"/>.</summary>
    public enum Language
    {
        English = 0,
        Japanese = 1,
        Korean = 2,
        ChineseSimplified = 3,
        ChineseTraditional = 4,
    }

    public static class Utils
    {
        public const int LanguageCount = 5;

        private static string cachedName = AsString.English;
        private static string announcedName = AsString.English;
        private static int cachedFrame = -1;
        private static int version;

        /// <summary>Raised when the player switches the game's language. Fired from the update loop.</summary>
        public static event Action<Language> LanguageChanged;

        /// <summary>Goes up by one every time the language changes. Cheap to compare against in a per-frame check.</summary>
        public static int LanguageVersion => version;

        /// <summary>The language the game is currently set to.</summary>
        public static Language CurrentLanguage => FromName(GetLangString());

        /// <summary>Current language as the game's own id (English, Japanese, Korean, ChineseS, ChineseT).</summary>
        public static string GetLangString()
        {
            int frame;
            try { frame = Time.frameCount; }
            catch (Exception) { return cachedName; }

            // The setting is read at most once per frame, no matter how many strings ask for it.
            if (frame != cachedFrame)
            {
                cachedFrame = frame;
                string name = GameLanguage.ReadName();
                if (IsKnown(name))
                {
                    cachedName = name;
                }
                else
                {
                    var system = GameLanguage.ReadSystem();
                    if (system.HasValue) cachedName = LanguageToString(system.Value);
                }
            }
            return cachedName;
        }

        /// <summary>Current language as a Unity enum. English if the game is not ready yet.</summary>
        public static SystemLanguage GetLanguage()
        {
            var system = GameLanguage.ReadSystem();
            if (system.HasValue) return system.Value;
            switch (CurrentLanguage)
            {
                case Language.ChineseSimplified: return SystemLanguage.ChineseSimplified;
                case Language.ChineseTraditional: return SystemLanguage.ChineseTraditional;
                case Language.Japanese: return SystemLanguage.Japanese;
                case Language.Korean: return SystemLanguage.Korean;
                default: return SystemLanguage.English;
            }
        }

        /// <summary>Converts Unity's language enum to the game's id. Everything unsupported is English.</summary>
        public static string LanguageToString(SystemLanguage lang)
        {
            switch (lang)
            {
                case SystemLanguage.ChineseSimplified: return AsString.ChineseSimplified;
                case SystemLanguage.ChineseTraditional: return AsString.ChineseTraditional;
                case SystemLanguage.Korean: return AsString.Korean;
                case SystemLanguage.Japanese: return AsString.Japanese;
                default: return AsString.English;
            }
        }

        public static string LanguageToString(Language lang) => AsString.All()[(int)lang];

        public static Language FromName(string name)
        {
            switch (name)
            {
                case AsString.Japanese: return Language.Japanese;
                case AsString.Korean: return Language.Korean;
                case AsString.ChineseSimplified: return Language.ChineseSimplified;
                case AsString.ChineseTraditional: return Language.ChineseTraditional;
                default: return Language.English;
            }
        }

        internal static bool IsKnown(string name)
        {
            return name == AsString.English || name == AsString.Japanese || name == AsString.Korean
                || name == AsString.ChineseSimplified || name == AsString.ChineseTraditional;
        }

        internal static void Poll()
        {
            // Compared against what was last announced, not the cache: any string read earlier this frame has already refreshed the cache.
            string now = GetLangString();
            if (announcedName == now) return;
            announcedName = now;
            version++;
            var handler = LanguageChanged;
            if (handler == null) return;
            foreach (Action<Language> item in handler.GetInvocationList())
            {
                try { item(FromName(now)); }
                catch (Exception e) { MelonLogger.Error("LocalizeLib: a LanguageChanged handler threw:\n" + e); }
            }
        }

        // Formatting helpers

        public static bool TryFormatAll(LocalString format, out LocalString result, params object[] args)
        {
            if (format == null) throw new ArgumentNullException(nameof(format));
            if (args == null) throw new ArgumentNullException(nameof(args));
            try
            {
                result = format.FormatAll(args);
                return true;
            }
            catch (FormatException)
            {
                result = null;
                return false;
            }
        }

        public static bool TryFormat(string format, out string result, params object[] args)
        {
            if (format == null) throw new ArgumentNullException(nameof(format));
            if (args == null) throw new ArgumentNullException(nameof(args));
            try
            {
                result = string.Format(format, args);
                return true;
            }
            catch (FormatException)
            {
                result = null;
                return false;
            }
        }

        /// <summary>True if the format string can take exactly this many arguments.</summary>
        public static bool IsFormattable(string format, int count)
        {
            return TryFormat(format, out _, new object[count]);
        }

        /// <summary>True if the format string of every language can take exactly this many arguments.</summary>
        public static bool IsFormattable(LocalString format, int count)
        {
            return TryFormatAll(format, out _, new object[count]);
        }

        /// <summary>The game's language ids. Handy because nobody remembers whether it is ChineseS or ChineseSimplified.</summary>
        public static class AsString
        {
            public const string ChineseSimplified = "ChineseS";
            public const string ChineseTraditional = "ChineseT";
            public const string Korean = "Korean";
            public const string Japanese = "Japanese";
            public const string English = "English";

            private static readonly string[] all = { English, Japanese, Korean, ChineseSimplified, ChineseTraditional };

            /// <summary>In the same order as the <see cref="LocalString"/> indexer.</summary>
            public static IReadOnlyList<string> All() => all;
        }
    }
}
