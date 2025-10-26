# Measurer

This is a simple C# Console Application designed to host and evaluate a variety of algorithms for different purposes. Whether you're experimenting with sorting techniques, searching strategies, or custom logic implementations, this app provides a structured environment to develop and benchmark them.

A dedicated class within the application is responsible for measuring the performance of each algorithm, helping you analyze execution time and efficiency across different scenarios.

## 🛠 Requirements

To run this application, you need:

- [.NET 9 SDK or higher](https://dotnet.microsoft.com/) (feel free to test in previous versions)
- A compatible IDE or terminal (e.g., Visual Studio, VS Code, or CLI)
- Windows, macOS, or Linux

## 📦 Getting Started

   ```bash
   git clone https://github.com/Doug-Vitor/measurer
   cd measurer/src/console
   dotnet run
   ```
## 📏 How to Measure

To evaluate the performance of your algorithms within this app, follow these steps:

### 1. Create a base class

Define a base class in `src/Measurer` that represents the algorithm category. This class should implements `src/Core/Interfaces/IMeasurable.cs`

```csharp
public abstract class AnyAlgorithm : IMeasurer;
```

### 2. Implement algorithm variants

Create multiple classes that inherit from the base class and implement the algorithm logic.

### 3. Measure Performance

In src/console/Program.cs, use the Measurer<TBase, TInput> class to benchmark all implementations of your base class.

```csharp
new Measurer<AnyAlgorithm>().Measure();
```