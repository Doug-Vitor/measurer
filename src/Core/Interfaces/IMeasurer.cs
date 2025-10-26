namespace Core.Interfaces;

/// <summary>
/// A measurer that can measure the performance of a given measurable.
/// </summary>
/// <typeparam name="TMeasurable">The measurable to measure.</typeparam>
/// <typeparam name="TInput">The input to the measurable.</typeparam>
public interface IMeasurer<TMeasurable, TInput> where TMeasurable : IMeasurable<TInput>
{
    void Measure(TInput input);
}
