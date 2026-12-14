using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LocalizeLib
{
    /// <summary>
    /// One text in every language the game ships with. Languages that were not filled in fall back to English.
    /// <code>
    /// var greeting = new LocalString { English = "Hello", Japanese = "こんにちは" };
    /// string text = greeting.Current();
    /// </code>
    /// A plain string converts to a LocalString that reads the same in every language.
    /// </summary>
    public class LocalString
    {
        private static readonly LocalString EmptyString = new LocalString();

        private string chineseSimplified;
        private string chineseTraditional;
        private string korean;
        private string japanese;

        public LocalString() { }

        /// <summary>Same text in every language.</summary>
        public LocalString(string setAll)
        {
            English = setAll;
        }

        /// <summary>The default. Used for every language that has no text of its own.</summary>
        public string English { get; set; }

        public string ChineseSimplified
        {
            get => chineseSimplified ?? English;
            set => chineseSimplified = value;
        }

        public string ChineseTraditional
        {
            get => chineseTraditional ?? English;
            set => chineseTraditional = value;
        }

        public string Korean
        {
            get => korean ?? English;
            set => korean = value;
        }

        public string Japanese
        {
            get => japanese ?? English;
            set => japanese = value;
        }

        /// <summary>The text for the language the game is set to right now.</summary>
        public string Current() => this[Utils.GetLangString()];

        public override string ToString() => Current();

        /// <summary>By language number, in the order English, Japanese, Korean, Chinese (simplified), Chinese (traditional).</summary>
        public string this[int i]
        {
            get
            {
                switch (i)
                {
                    case 0: return English;
                    case 1: return Japanese;
                    case 2: return Korean;
                    case 3: return ChineseSimplified;
                    case 4: return ChineseTraditional;
                    default: throw new IndexOutOfRangeException();
                }
            }
            private set
            {
                switch (i)
                {
                    case 0: English = value; break;
                    case 1: Japanese = value; break;
                    case 2: Korean = value; break;
                    case 3: ChineseSimplified = value; break;
                    case 4: ChineseTraditional = value; break;
                    default: throw new IndexOutOfRangeException();
                }
            }
        }

        public string this[Language language] => this[(int)language];

        /// <summary>By the game's language id (English, Japanese, Korean, ChineseS, ChineseT). Unknown ids give English.</summary>
        public string this[string lang] => this[(int)Utils.FromName(lang)];

        /// <summary>The game's language id for a language number.</summary>
        public static string GetLanguage(int i) => Utils.AsString.All()[i];

        /// <summary>One row per language: the language id, then the text of each given string in that language.</summary>
        public static IEnumerable<string[]> GetContents(params LocalString[] objects)
        {
            for (int i = 0; i < Utils.LanguageCount; i++)
            {
                var row = new string[objects.Length + 1];
                row[0] = GetLanguage(i);
                for (int j = 0; j < objects.Length; j++)
                {
                    row[j + 1] = objects[j]?[i];
                }
                yield return row;
            }
        }

        public IEnumerable<string[]> GetContents()
        {
            for (int i = 0; i < Utils.LanguageCount; i++)
            {
                yield return new[] { GetLanguage(i), this[i] };
            }
        }

        /// <summary>Copy that no longer shares anything with this one.</summary>
        public LocalString Copy()
        {
            var result = new LocalString { English = English };
            result.chineseSimplified = chineseSimplified;
            result.chineseTraditional = chineseTraditional;
            result.korean = korean;
            result.japanese = japanese;
            return result;
        }

        /// <summary>
        /// A copy where every language is run through string.Format. Arguments that are LocalStrings
        /// are inserted in the language being formatted.
        /// </summary>
        public LocalString FormatAll(params object[] args)
        {
            if (args == null || args.Length == 0) return Copy();

            var result = new LocalString();
            for (int i = 0; i < Utils.LanguageCount; i++)
            {
                string format = this[i];
                if (format == null) continue;
                int language = i;
                var localArgs = args.Select(a => a is LocalString s ? s[language] : a).ToArray();
                result[i] = string.Format(format, localArgs);
            }
            return result;
        }

        public static implicit operator LocalString(string s) => s == null ? null : new LocalString(s);

        /// <summary>Joins the strings language by language with a separator between them.</summary>
        public static LocalString Concat(LocalString separator, params LocalString[] strings)
        {
            if (strings == null || strings.Length == 0) return new LocalString();
            separator = separator ?? EmptyString;

            var result = new LocalString();
            for (int language = 0; language < Utils.LanguageCount; language++)
            {
                var builder = new StringBuilder();
                for (int i = 0; i < strings.Length; i++)
                {
                    if (i > 0) builder.Append(separator[language]);
                    builder.Append(strings[i]?[language]);
                }
                result[language] = builder.ToString();
            }
            return result;
        }

        public static LocalString Concat(LocalString separator, IEnumerable<LocalString> strings)
        {
            return Concat(separator, strings?.ToArray());
        }

        public static LocalString Concat(IEnumerable<LocalString> strings)
        {
            return Concat(null, strings);
        }
    }
}
