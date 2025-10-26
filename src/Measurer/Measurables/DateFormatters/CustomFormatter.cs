namespace Measurer.Measurables.DateFormatters;

public class CustomFormatter : BaseDateFormatterMeasurable
{
    private static readonly string[] _weekdays = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    private static readonly string[] _months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    private static readonly Dictionary<string, Func<DateTime, string>> _replacements = new()
    {
      { "dd", (date) => date.Day.ToString() },
      { "DD", (date) => GetWeekday(date) },
      { "mm", (date) => date.Month.ToString() },
      { "MM", (date) => GetMonth(date) },
    };

    protected static string GetWeekday(DateTime date)
      => _weekdays[(int)date.DayOfWeek];

    protected static string GetMonth(DateTime date)
      => _months[date.Month - 1];

    public override void Run(string input)
    {
        var pattern = input.Split('/');
        var day = pattern.ElementAtOrDefault(0);
        var month = pattern.ElementAtOrDefault(1);
        var year = pattern.ElementAtOrDefault(2);

        foreach (var date in _dates)
          string.Format(
            "{0}/{1}/{2}",
            _replacements[day](date),
            _replacements[month](date),
            date.Year
          );
    }
}