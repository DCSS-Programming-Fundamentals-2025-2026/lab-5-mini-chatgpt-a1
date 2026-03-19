namespace Lib.Corpus.Processing;

public static class CorpusSplitter
{
    public static Corpus Split(string text, double validationFraction)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new Corpus(string.Empty, string.Empty);
        }

        int valLength = (int)(text.Length * validationFraction);
        int trainLength = text.Length - valLength;

        string trainText = text.Substring(0, trainLength);
        string valText = text.Substring(trainLength);

        return new Corpus(trainText, valText);
    }
}