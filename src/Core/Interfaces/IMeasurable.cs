namespace Core.Interfaces;

/// <summary>
/// A measurable that can be measured.
/// </summary>
/// <typeparam name="T">The input to the measurable.</typeparam>
public interface IMeasurable<T>
{
    void Run(T input);
}
