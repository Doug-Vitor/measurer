using System.Text.Json;
using Core.Interfaces;

namespace Measurer.Measurables.DateFormatters;

public abstract class BaseDateFormatterMeasurable : IMeasurable<string>
{    protected readonly IEnumerable<DateTime> _dates;

    public BaseDateFormatterMeasurable()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "json/dates.json");
        var json = File.ReadAllText(path);
        _dates = JsonSerializer.Deserialize<IEnumerable<DateTime>>(json)!;
    }

    public abstract void Run(string input);
}