<p align="center">
  <img src="src/code/SPhysics/icon.png" alt="SPhysics" width="50"/>
</p>

# SPhysics

![GitHub repo size](https://img.shields.io/github/repo-size/jirikostiha/sphysics)
![GitHub code size](https://img.shields.io/github/languages/code-size/jirikostiha/sphysics)
![Nuget](https://img.shields.io/nuget/dt/SPhysics)  
[![Build](https://github.com/jirikostiha/sphysics/actions/workflows/build.yml/badge.svg)](https://github.com/jirikostiha/sphysics/actions/workflows/build.yml)
[![Code Analysis](https://github.com/jirikostiha/sphysics/actions/workflows/code-analysis.yml/badge.svg)](https://github.com/jirikostiha/sphysics/actions/workflows/code-analysis.yml)
[![Code Lint](https://github.com/jirikostiha/sphysics/actions/workflows/lint-code.yml/badge.svg)](https://github.com/jirikostiha/sphysics/actions/workflows/lint-code.yml)
[![Documentation](https://img.shields.io/badge/docs-DocFX-blue.svg)](https://jirikostiha.github.io/sphysics/)

Physics for .NET, written against
[generic math](https://learn.microsoft.com/en-us/dotnet/standard/generics/math).
Every formula is generic over the numeric type, so the same call site works for `double`,
`float`, `decimal` or `Half` without overloads or casting. Builds on top of
[SMath](https://github.com/jirikostiha/smath).

## Documentation

Full API reference, guides, and performance benchmarks are available on the [Documentation Website](https://jirikostiha.github.io/sphysics/).

## Design

**Generic over the number type.** Constraints express the physics rather than a concrete
type: a formula needing a square root asks for `IRootFunctions<N>`, one needing only
addition asks for `INumberBase<N>`. Passing a type that cannot support the operation is a
compile error.

**Static and allocation free.** There are no wrapper structs for quantities or vectors.
Values are plain scalars and tuples, so they stay on the stack and interoperate with any
other library. All entry points are static.

**Names that read as the formula.** Types are named after the quantity being computed,
giving call sites like `GravitationalForce.FromMasses(m1, m2, r)` or
`KineticEnergy.Linear(m, v)`.

## Contents

| Namespace | Types |
| --- | --- |
| `SPhysics` | constants `GravitationalConstant`, `SpeedOfLight`, `PlanckConstant`, `BoltzmannConstant`, `AvogadroConstant`, `MolarGasConstant`, `WienConstant`; bodies as members of the SMath shapes: `Circle.Region`, `Ellipse.Region`, `Rectangle.Region`, `Square.Region`, `Triangle.Region`, `Sphere.Region`, `SphericalShell.Region`, `Ellipsoid.Region`, `Cuboid.Region`, `Cube.Region`, `Cylinder.Region`, `Cone.Region`, `Torus.Region` |
| `SPhysics.Mechanics` | `Length`, `Mass`, `Time`, `Distance`, `Velocity`, `Acceleration`, `Jerk`, `PlaneAngle`, `SolidAngle`, `Frequency`, `AngularVelocity`, `AngularAcceleration`, `Force`, `FrictionForce`, `Momentum`, `Impulse`, `AngularMomentum`, `Torque`, `Precession`, `Work`, `Power`, `Energy`, `KineticEnergy`, `PotentialEnergy`, `Density`, `Volume`, `CenterOfMass`, `CenterOfGravity`, `MomentOfInertia`, `InertiaTensor`, `RadiusOfGyration`, `ReducedMass` |
| `SPhysics.Mechanics.Collisions` | `ElasticCollision`, `InelasticCollision`, `Restitution`, `Bounce` |
| `SPhysics.Gravitation` | `Gravity`, `GravitationalForce`, `GravitationalIntensity`, `GravitationalPotential`, `GravitationalEnergy` |
| `SPhysics.CelestialMechanics` | `Barycenter`, `EscapeVelocity`, `MeanAnomaly`, `MeanMotion`, `OrbitalEccentricity`, `OrbitalPeriod`, `SemiMajorAxis`, `TrueAnomaly`, `OrbitalVelocity`, `HillSphere`, `SphereOfInfluence`, `RocheLimit`, `EccentricAnomaly`, `OrbitalStateVectors`, `MeanLongitude`, `OrbitalElements`, `SpecificOrbitalEnergy`, `SpecificAngularMomentum`, `Apsis`, `SemiLatusRectum`, `OrbitalRadius`, `FlightPathAngle`, `EccentricityVector`, `TimeOfFlight`, `MassFunction`, `TidalLockingTime`, `HyperbolicAnomaly`, `ParabolicAnomaly`, `ExcessVelocity`, `CharacteristicEnergy`, `TurnAngle`, `ImpactParameter`, `UniversalAnomaly`, `LagrangeCoefficients`, `DeltaV`, `LagrangePoint`, `JacobiConstant` |
| `SPhysics.Fluids` | `Pressure`, `DragForce`, `BuoyantForce`, `ReynoldsNumber`, `SpeedOfSound`; the fluid members of mechanics stay on their quantity, `Velocity.Terminal`, `Velocity.Torricelli` |
| `SPhysics.Thermodynamics` | `Temperature`, `AmountOfSubstance`, `NumberDensity`, `MeanFreePath`, `Heat`, `ThermalRadiation`, `BoilingPoint`, `MeltingPoint`, `VaporPressure`, `ScaleHeight`, `LapseRate`, `JeansParameter`, `JeansEscape` |
| `SPhysics.Radiation` | `AbsorbedDose`, `Irradiance`, `LuminousIntensity`, `OpticalDepth`, `Transmittance` |
| `SPhysics.Electromagnetism` | `ElectricCurrent` |
| `SPhysics.Simulation` | `NBodyGravity`, `NBodyIrradiance`, `VelocityVerlet` |

## Setup

```xml
<PackageReference Include="SPhysics" Version="X.X.X" />
```

Replace `X.X.X` with the current version from [NuGet](https://www.nuget.org/packages/SPhysics).
The package targets `net10.0`.

## Usage

Gravitation, with the numeric type inferred from the arguments:

```cs
using SPhysics;
using SPhysics.CelestialMechanics;
using SPhysics.Gravitation;

const double G = GravitationalConstant.Value;

// Newton's law of universal gravitation between two point bodies, negative as it attracts
var force = GravitationalForce.FromMasses(mass1: 5.972e24, mass2: 7.342e22, distance: 3.844e8);

// Escape velocity from a spherically symmetric body of given mass and radius
var vEsc = EscapeVelocity.FromMass(mass: 5.972e24, distance: 6.371e6, gravitationalConstant: G);
```

Energy and motion:

```cs
using SPhysics.Gravitation;
using SPhysics.Mechanics;

// Linear kinetic energy
var keLinear = KineticEnergy.Linear(mass: 1.5, velocity: 12.0);

// Spinning kinetic energy
var keSpin = KineticEnergy.Spinning(momentOfInertia: 0.4, angularVelocity: 3.0);

// Gravitational potential energy between two bodies
var epg = GravitationalEnergy.FromMasses(mass1: 5.972e24, mass2: 1.5, distance: 6.371e6);
```

Net gravitational force on one body from all the others:

```cs
using SPhysics;
using SPhysics.Gravitation;

(double X, double Y)[] positions = [(0, 0), (3.844e8, 0), (1.496e11, 0)];
double[] masses = [5.972e24, 7.342e22, 1.989e30];

var (fx, fy) = GravitationalForce.FromBodies<double>(positions, masses, index: 0, gravitationalConstant: GravitationalConstant.Value);
```

A body is the SMath shape it is made of: its geometry comes from SMath, its physics from SPhysics,
under the same name:

```cs
using SMath.Geometry3D;
using SPhysics;

var volume = Sphere.Region.Volume.FromRadius(0.5);                  // SMath
var mass = Sphere.Region.Mass.FromDensity(7_870.0, 0.5);            // SPhysics
var inertia = Sphere.Region.MomentOfInertia.FromMass(mass, 0.5);    // SPhysics
```

A ball bouncing off a floor. `restitution` and `restingSpeed` are both plain numbers, so name them
to keep them from being swapped unnoticed:

```cs
using SPhysics.Mechanics.Collisions;

const double g = 9.81, dt = 0.001;
(double X, double Y) position = (0, 0.4), velocity = (1, -3);

// 0.8 of the normal speed comes back; an approach slower than the pull of one step stays on the floor
(position, velocity) = Bounce.OffPlane(position, velocity, radius: 0.5,
    point: (0.0, 0.0), normal: (0.0, 1.0), restitution: 0.8, restingSpeed: 2 * g * dt) ?? (position, velocity);
```

## Performance

`NBodyGravity` evaluates all pairs, O(n^2), in one of two kernels:

- **Vectorized** across the pairs: one `Vector<T>` evaluates 8 float or 4 double pairs at once with AVX2.
  The overloads over tuples copy the components into pooled spans first; `NBodyGravity.Soa` takes them in separate
  spans (structure of arrays) and skips the copies.
- **Scalar**, `NBodyGravity.Scalar`: pair by pair on the tuples, no copies.

`NBodyGravity.Soa` and `NBodyIrradiance.Soa` also compute a **range of targets** only, so a caller can split the bodies
across threads; the library starts none. Gravity then evaluates every pair twice, once for each of its bodies.
`GravitationalPotential.Soa.Softened` sums the potential of all bodies at a point.

The overloads with a gravitational constant per body take an optional **cutoff**: a pair farther apart is skipped, which limits the reach of gravity in a
simulation. It is a numerical tool like the softening, not a law of physics, and the one exception to the rule that
SPhysics holds only real physics; the remarks of `NBodyGravity` explain it.

Time of one evaluation, float bodies, a gravitational constant per body
([NBodyGravityBenchmark](src/quality/SPhysics.Benchmarks/NBodyGravityBenchmark.cs), x64 with AVX2):

| Overloads | 4 bodies | 16 | 64 | 512 | 3000 |
| --- | ---: | ---: | ---: | ---: | ---: |
| `NBodyGravity.Scalar`, 2D | 55 ns | 0.72 µs | 11.9 µs | 0.76 ms | 26.0 ms |
| `NBodyGravity`, 2D | 123 ns | 0.78 µs | 4.6 µs | 0.12 ms | 3.6 ms |
| `NBodyGravity.Soa`, 2D | 87 ns | 0.74 µs | 4.2 µs | 0.12 ms | 3.5 ms |
| `NBodyGravity.Scalar`, 3D | 71 ns | 0.98 µs | 16.2 µs | 1.04 ms | 35.4 ms |
| `NBodyGravity`, 3D | 169 ns | 0.94 µs | 5.9 µs | 0.17 ms | 5.0 ms |
| `NBodyGravity.Soa`, 3D | 103 ns | 0.84 µs | 5.6 µs | 0.17 ms | 5.0 ms |

- The scalar kernel is faster below about 16 bodies; from there the vectorized one wins, 7x for thousands of bodies.
  The caller picks the kernel for its body count.
- The kernels differ in rounding. The vectorized one sums the pulls on a body in several lanes, so its rounding
  depends on the vector width: reproducible on one machine, not across machines with different vector widths.
  The scalar one is reproducible everywhere.
- `VelocityVerlet.Soa` advances the structure of arrays, bitwise identical to the tuple steps.

## Contributing

Ideas, bug reports and pull requests are welcome. Open an
[issue](https://github.com/jirikostiha/sphysics/issues/new/choose) to propose a change, or send a
[pull request](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/creating-a-pull-request)
directly.

## License

Project is under the [MIT NON-AI License](./LICENSE), which forbids using it for AI training. The copyright holder reserves the right to text and data mining under Article 4(3) of Directive (EU) 2019/790.
