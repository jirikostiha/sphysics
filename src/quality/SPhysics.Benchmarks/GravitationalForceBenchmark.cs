using BenchmarkDotNet.Attributes;
using SPhysics.Gravitation;

namespace SPhysics;

#pragma warning disable CA1822 // Mark members as static

public class GravitationalForceBenchmark
{
    private const int N = 10000;
    private const double G = GravitationalConstant.Value;

    [Benchmark]
    public double FromMasses()
    {
        var sum = 0d;
        for (double i = 1; i < N; i++)
            sum += GravitationalForce.FromMasses(i, i + 3, i * 10);

        return sum;
    }
}
