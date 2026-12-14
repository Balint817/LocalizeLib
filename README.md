# LocalizeLib

A string with one text per game language.

```csharp
var title = new LocalString { English = "Close", Japanese = "閉じる" };
string shown = title.Current();   // follows the game's language
LocalString plain = "Hello";      // one text for every language
```

Languages missing from a `LocalString` fall back to English. `LocalString.FormatAll`, `Concat` and `Copy` return new strings.

`LocalizeLib.Utils` has `CurrentLanguage`, `LanguageVersion` (increases whenever the language changes, handy for caching) and the `LanguageChanged` event. The language is read once per frame and compared with the last one, not on every `Current()` call.
