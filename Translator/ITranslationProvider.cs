using System.Collections.Generic;

namespace Translator
{
    public interface ITranslationProvider
    {
        string[] SourceLanguages { get; }
        string[] TargetLanguages { get; }
        bool Translate(string word, string sourceLang, string targetLang, out List<Term> terms, out string error);
    }
}
