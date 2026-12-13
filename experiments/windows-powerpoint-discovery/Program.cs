using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private static readonly Guid PowerPointClsid =
        new("91493441-5A91-11CF-8700-00AA0060263B");

    [DllImport("oleaut32.dll", PreserveSig = false)]
    private static extern void GetActiveObject(
        ref Guid rclsid,
        IntPtr reserved,
        [MarshalAs(UnmanagedType.IUnknown)] out object instance);

    private static int Main()
    {
        string runId = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        string outputDirectory = Path.Combine(
            Environment.CurrentDirectory, "artifacts",
            "powerpoint-discovery", runId);
        Directory.CreateDirectory(outputDirectory);

        var report = new Dictionary<string, object?>
        {
            ["experiment"] = "Windows PowerPoint COM discovery",
            ["run_id"] = runId,
            ["started_at"] = DateTimeOffset.Now,
            ["scope"] = "Read-only COM inspection; no application or document actions"
        };

        try
        {
            object instance;
            Guid clsid = PowerPointClsid;
            GetActiveObject(ref clsid, IntPtr.Zero, out instance);
            dynamic app = instance;

            report["connection"] = "connected_to_running_instance";
            report["application"] = ReadProperties(app,
                "Name", "Version", "Build", "HWND");

            var presentations = new List<object?>();
            dynamic collection = app.Presentations;
            int count = Convert.ToInt32(collection.Count);
            report["presentation_count"] = count;

            for (int i = 1; i <= count; i++)
            {
                try
                {
                    dynamic presentation = collection.Item(i);
                    presentations.Add(InspectPresentation(presentation));
                }
                catch (Exception ex)
                {
                    presentations.Add(new
                    {
                        collection_index = i,
                        inspection_error = Error(ex)
                    });
                }
            }

            report["presentations"] = presentations;
            report["active_presentation"] = TryRead(() =>
            {
                dynamic active = app.ActivePresentation;
                return InspectPresentation(active);
            });

            report["finished_at"] = DateTimeOffset.Now;
            report["status"] = "completed_with_property_level_errors_recorded";
        }
        catch (Exception ex)
        {
            report["connection"] = "failed";
            report["connection_error"] = Error(ex);
            report["status"] = "connection_failed";
        }

        string jsonPath = Path.Combine(outputDirectory, "inspection.json");
        string json = JsonSerializer.Serialize(report,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json, new UTF8Encoding(false));

        Console.WriteLine("WINDOWS POWERPOINT COM DISCOVERY");
        Console.WriteLine($"Estado: {report["status"]}");
        Console.WriteLine($"Informe: {jsonPath}");
        Console.WriteLine("No se invocaron métodos de selección, activación ni modificación.");
        return Equals(report["status"], "connection_failed") ? 1 : 0;
    }

    private static object InspectPresentation(dynamic presentation)
    {
        var result = new Dictionary<string, object?>
        {
            ["identity"] = ReadProperties(presentation,
                "Name", "FullName", "Path", "Saved", "ReadOnly"),
            ["slides"] = new List<object?>()
        };

        dynamic slides = presentation.Slides;
        int slideCount = Convert.ToInt32(slides.Count);
        result["slide_count"] = slideCount;

        var slideResults = (List<object?>)result["slides"]!;
        for (int i = 1; i <= slideCount; i++)
        {
            try
            {
                dynamic slide = slides.Item(i);
                var slideResult = new Dictionary<string, object?>
                {
                    ["properties"] = ReadProperties(slide,
                        "SlideID", "SlideIndex", "Name", "SlideNumber", "Layout"),
                    ["shapes"] = new List<object?>()
                };

                dynamic shapes = slide.Shapes;
                int shapeCount = Convert.ToInt32(shapes.Count);
                slideResult["shape_count"] = shapeCount;
                var shapeResults = (List<object?>)slideResult["shapes"]!;

                for (int j = 1; j <= shapeCount; j++)
                {
                    try
                    {
                        dynamic shape = shapes.Item(j);
                        shapeResults.Add(InspectShape(shape, $"slide[{i}]/shape[{j}]"));
                    }
                    catch (Exception ex)
                    {
                        shapeResults.Add(new { collection_index = j, inspection_error = Error(ex) });
                    }
                }

                slideResults.Add(slideResult);
            }
            catch (Exception ex)
            {
                slideResults.Add(new { collection_index = i, inspection_error = Error(ex) });
            }
        }

        return result;
    }

    private static object InspectShape(dynamic shape, string path)
    {
        var result = new Dictionary<string, object?>
        {
            ["path"] = path,
            ["properties"] = ReadProperties(shape,
                "Id", "Name", "Type", "AutoShapeType",
                "Left", "Top", "Width", "Height", "Rotation",
                "Visible", "ZOrderPosition", "AlternativeText",
                "Title", "Description", "LinkFormat")
        };

        // Text inspection is conditional; unsupported properties are recorded, not treated as empty.
        result["text"] = TryRead(() =>
        {
            if (Convert.ToInt32(shape.HasTextFrame) == 0)
                return new { has_text_frame = false };
            dynamic frame = shape.TextFrame;
            bool hasText = Convert.ToInt32(frame.HasText) != 0;
            return new
            {
                has_text_frame = true,
                has_text = hasText,
                text = hasText ? (string?)frame.TextRange.Text : null
            };
        });

        result["table"] = TryRead(() =>
        {
            if (Convert.ToInt32(shape.HasTable) == 0)
                return null;
            dynamic table = shape.Table;
            int rows = Convert.ToInt32(table.Rows.Count);
            int columns = Convert.ToInt32(table.Columns.Count);
            var cells = new List<object?>();
            for (int r = 1; r <= rows; r++)
            for (int c = 1; c <= columns; c++)
            {
                try
                {
                    dynamic cell = table.Cell(r, c).Shape;
                    cells.Add(new { row = r, column = c, text = (string?)cell.TextFrame.TextRange.Text });
                }
                catch (Exception ex)
                {
                    cells.Add(new { row = r, column = c, error = Error(ex) });
                }
            }
            return new { rows, columns, cells };
        });

        result["chart"] = TryRead(() =>
        {
            if (Convert.ToInt32(shape.HasChart) == 0)
                return null;
            dynamic chart = shape.Chart;
            var chartInfo = new Dictionary<string, object?>
            {
                ["properties"] = ReadProperties(chart, "ChartType", "HasTitle", "HasLegend"),
                ["title"] = TryRead(() => (string?)chart.ChartTitle.Text),
                ["series"] = new List<object?>()
            };
            dynamic seriesCollection = chart.SeriesCollection();
            int seriesCount = Convert.ToInt32(seriesCollection.Count);
            var series = (List<object?>)chartInfo["series"]!;
            for (int k = 1; k <= seriesCount; k++)
            {
                try
                {
                    dynamic item = seriesCollection.Item(k);
                    series.Add(new
                    {
                        properties = ReadProperties(item, "Name", "Formula"),
                        values = TryRead(() => Normalize((object?)item.Values)),
                        x_values = TryRead(() => Normalize((object?)item.XValues))
                    });
                }
                catch (Exception ex) { series.Add(new { index = k, error = Error(ex) }); }
            }
            return chartInfo;
        });

        result["group_items"] = TryRead(() =>
        {
            // msoGroup = 6. Do not ungroup or otherwise manipulate the group.
            if (Convert.ToInt32(shape.Type) != 6)
                return null;
            dynamic items = shape.GroupItems;
            int count = Convert.ToInt32(items.Count);
            var members = new List<object?>();
            for (int k = 1; k <= count; k++)
            {
                try { members.Add(InspectShape(items.Item(k), $"{path}/group[{k}]")); }
                catch (Exception ex) { members.Add(new { index = k, error = Error(ex) }); }
            }
            return members;
        });

        return result;
    }

    private static Dictionary<string, object?> ReadProperties(
        dynamic target, params string[] names)
    {
        var values = new Dictionary<string, object?>();
        foreach (string name in names)
            values[name] = TryRead(() =>
            {
                object? value = target.GetType().InvokeMember(
                    name,
                    System.Reflection.BindingFlags.GetProperty,
                    null, target, null);
                return Normalize(value);
            });
        return values;
    }

    private static object? TryRead(Func<object?> read)
    {
        try { return read(); }
        catch (Exception ex) { return new { unavailable = true, error = Error(ex) }; }
    }

    private static object? Normalize(object? value)
    {
        if (value is null) return null;
        if (value is string || value.GetType().IsPrimitive || value is decimal)
            return value;
        if (Marshal.IsComObject(value))
            return value.ToString();
        if (value is Array array)
        {
            var items = new List<object?>();
            foreach (var item in array) items.Add(Normalize(item));
            return items;
        }
        return value.ToString();
    }

    private static string Error(Exception ex)
    {
        Exception actual = ex is System.Reflection.TargetInvocationException &&
            ex.InnerException is not null ? ex.InnerException : ex;
        return $"{actual.GetType().Name}: {actual.Message}";
    }
}
