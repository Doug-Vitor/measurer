namespace Measurer.Measurables.DateFormatters;

public class SystemFormatter : BaseDateFormatterMeasurable
{
    public override void Run(string input)
    {
        foreach (var date in _dates) date.ToString(input);
    }
}