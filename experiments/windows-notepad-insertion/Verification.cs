namespace WindowsNotepadInsertion;

public static class Verification
{
    public static VerificationResult Compare(LoadedFixture fixture, string actual)
    {
        string expected = fixture.ExpectedText;
        int prefixLength = fixture.Definition.CaretOffset;
        int suffixStart = prefixLength;

        bool prefixPreserved =
            actual.Length >= prefixLength &&
            string.Equals(actual[..prefixLength], fixture.InitialText[..prefixLength], StringComparison.Ordinal);

        bool suffixPreserved =
            actual.Length >= fixture.InitialText.Length - (fixture.Definition.CaretOffset) &&
            string.Equals(
                actual[Math.Max(0, actual.Length - (fixture.InitialText.Length - suffixStart))..],
                fixture.InitialText[suffixStart..],
                StringComparison.Ordinal);

        bool insertedMatched =
            actual.Contains(fixture.InsertText, StringComparison.Ordinal);

        bool exact = string.Equals(actual, expected, StringComparison.Ordinal);
        var differences = new List<TextDifference>();

        if (!exact)
        {
            int first = 0;
            int limit = Math.Min(expected.Length, actual.Length);
            while (first < limit && expected[first] == actual[first]) first++;

            int contextStart = Math.Max(0, first - 20);
            int expectedEnd = Math.Min(expected.Length, first + 40);
            int actualEnd = Math.Min(actual.Length, first + 40);
            differences.Add(new TextDifference(
                first,
                first < expected.Length ? Escape(expected[first].ToString()) : "<EOF>",
                first < actual.Length ? Escape(actual[first].ToString()) : "<EOF>",
                Escape(expected[contextStart..expectedEnd]),
                Escape(actual[contextStart..actualEnd])));
        }

        return new VerificationResult
        {
            ExpectedText = expected,
            ActualText = actual,
            ExpectedUtf16Length = expected.Length,
            ActualUtf16Length = actual.Length,
            IsExactMatch = exact,
            PrefixPreserved = prefixPreserved,
            SuffixPreserved = suffixPreserved,
            InsertedContentMatched = insertedMatched,
            Differences = differences
        };
    }

    public static Outcome Classify(LoadedFixture fixture, VerificationResult verification)
    {
        if (verification.IsExactMatch) return Outcome.Passed;

        string initial = fixture.InitialText;
        string insertion = fixture.InsertText;
        int offset = fixture.Definition.CaretOffset;

        // Partial means a non-empty prefix of the requested text was inserted,
        // while the original prefix and suffix remain exactly preserved.
        for (int length = 1; length < insertion.Length; length++)
        {
            if (char.IsHighSurrogate(insertion[length - 1]) &&
                length < insertion.Length &&
                char.IsLowSurrogate(insertion[length]))
                continue;

            string partialExpected = initial.Insert(offset, insertion[..length]);
            if (string.Equals(verification.ActualText, partialExpected, StringComparison.Ordinal))
                return Outcome.PartiallyApplied;
        }

        return Outcome.Failed;
    }

    private static string Escape(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
             .Replace("\r", "\\r", StringComparison.Ordinal)
             .Replace("\n", "\\n", StringComparison.Ordinal)
             .Replace("\t", "\\t", StringComparison.Ordinal);
}
