using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WindowsNotepadInsertion;

public static class FixtureLoader
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    public static IReadOnlyList<string> Discover(string fixturesRoot)
    {
        if (!Directory.Exists(fixturesRoot))
            throw new DirectoryNotFoundException($"No existe el directorio de fixtures: {fixturesRoot}");

        return Directory.GetDirectories(fixturesRoot)
            .OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal)
            .ToArray();
    }

    public static LoadedFixture Load(string directory)
    {
        string definitionPath = Path.Combine(directory, "test.json");
        if (!File.Exists(definitionPath))
            throw new InvalidDataException($"Falta {definitionPath}");

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        var definition = JsonSerializer.Deserialize<FixtureDefinition>(
            File.ReadAllText(definitionPath, StrictUtf8), options)
            ?? throw new InvalidDataException("test.json no contiene una definición válida.");

        if (!string.Equals(definition.Encoding, "UTF-8", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La versión inicial del runner admite únicamente UTF-8.");

        byte[] initialBytes = ReadBytes(directory, definition.InitialFile);
        byte[] insertBytes = ReadBytes(directory, definition.InsertFile);
        byte[] expectedBytes = ReadBytes(directory, definition.ExpectedFile);

        string initial = Decode(initialBytes, definition.InitialFile);
        string insert = Decode(insertBytes, definition.InsertFile);
        string expected = Decode(expectedBytes, definition.ExpectedFile);

        if (string.IsNullOrEmpty(insert))
            throw new InvalidDataException("insert.txt no puede estar vacío.");

        if (definition.CaretOffset < 0 || definition.CaretOffset > initial.Length)
            throw new InvalidDataException($"CaretOffset {definition.CaretOffset} queda fuera del documento inicial ({initial.Length} unidades UTF-16).");

        // UIA's absolute range offset is compared with a UTF-16 offset; the prefix before the caret is ASCII in this experiment.
        if (initial[..definition.CaretOffset].Any(character => character > 0x7f))
            throw new InvalidDataException("El prefijo anterior al caret debe ser ASCII para que CaretOffset UTF-16 sea inequívoco en esta batería.");

        string calculated = initial.Insert(definition.CaretOffset, insert);
        if (!string.Equals(calculated, expected, StringComparison.Ordinal))
            throw new InvalidDataException(
                "Fixture inconsistente: expected.txt no coincide exactamente con initial.Insert(CaretOffset, insert). " +
                "No se aplicó normalización de Unicode, espacios ni finales de línea.");

        return new LoadedFixture(
            definition, directory, initialBytes, insertBytes, expectedBytes,
            initial, insert, expected);
    }

    private static byte[] ReadBytes(string directory, string fileName)
    {
        string path = Path.Combine(directory, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"No existe el archivo del fixture: {path}", path);
        return File.ReadAllBytes(path);
    }

    private static string Decode(byte[] bytes, string fileName)
    {
        // UTF-8 is decoded strictly; no BOM removal or newline conversion is performed.
        if (bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }))
            throw new InvalidDataException($"{fileName}: UTF-8 BOM no permitido; los fixtures usan UTF-8 sin BOM.");
        try { return StrictUtf8.GetString(bytes); }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidDataException($"{fileName} no contiene UTF-8 válido.", ex);
        }
    }
}
