using System.Reflection;
using Core.Interfaces;

namespace Measurer;

/// <summary>
/// It will load all the subclasses of TMeasurable and create an instance of each one.
/// Then, it will measure the performance of each measurable by running it with the given input.
/// </summary>
/// <typeparam name="TMeasurable">The measurable to measure.</typeparam>
/// <typeparam name="TInput">The input to the measurable.</typeparam>
public class Measurer<TMeasurable, TInput> : IMeasurer<TMeasurable, TInput>
  where TMeasurable : IMeasurable<TInput>
{
    protected readonly IEnumerable<TMeasurable> Measurables;

    public Measurer()
    {
        Measurables = Assembly.GetExecutingAssembly().GetTypes()
          .Where(t => t.IsSubclassOf(typeof(TMeasurable)))
          .Select(t => (TMeasurable)Activator.CreateInstance(t));
    }

    public void Measure(TInput input)
    {
        foreach (var measurable in Measurables)
        {
            var start = DateTime.Now;
            measurable.Run(input);
            var end = DateTime.Now;
            var duration = end - start;
            Console.WriteLine($"{measurable.GetType().Name}: {duration.TotalMilliseconds}ms");
        }
    }
}
