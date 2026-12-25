# SPhysics Documentation

Physics for .NET, written against [generic math](https://learn.microsoft.com/en-us/dotnet/standard/generics/math).
Every formula is generic over the numeric type, so the same call site works for `double`, `float`, `decimal` or `Half` without overloads or casting. Builds on top of [SMath](https://github.com/jirikostiha/smath).

---

## Design Principles

- **Generic over the number type:** Constraints express the physics rather than a concrete type: a formula needing a square root asks for `IRootFunctions<N>`, one needing only addition asks for `INumberBase<N>`. Passing a type that cannot support the operation is a compile error.
- **Static and allocation free:** There are no wrapper structs for quantities or vectors. Values are plain scalars and tuples, so they stay on the stack and interoperate with any other library. All entry points are static.
- **Names that read as the formula:** Types are named after the quantity being computed, giving call sites like `GravitationalForce.FromMasses(m1, m2, r)` or `KineticEnergy.Linear(m, v)`.

---

## Installation

Install the NuGet package:

```shell
dotnet add package SPhysics
```

---

## Quick Navigation

- [API Reference](api/index.md) - Full reference documentation for all namespaces, types, and physical formulas.
- [GitHub Repository](https://github.com/jirikostiha/sphysics) - Source code, issues, and discussions.

---

## Overview of Modules

| Namespace | Types & Capabilities |
| :--- | :--- |
| **`SPhysics`** | constants `GravitationalConstant`, `SpeedOfLight`, `PlanckConstant`, `BoltzmannConstant`, `AvogadroConstant`, `MolarGasConstant`, `WienConstant`; bodies as members of the SMath shapes: `Circle.Region`, `Ellipse.Region`, `Rectangle.Region`, `Square.Region`, `Triangle.Region`, `Sphere.Region`, `SphericalShell.Region`, `Ellipsoid.Region`, `Cuboid.Region`, `Cube.Region`, `Cylinder.Region`, `Cone.Region`, `Torus.Region` |
| **`SPhysics.Mechanics`** | `Length`, `Mass`, `Time`, `Distance`, `Velocity`, `Acceleration`, `Jerk`, `PlaneAngle`, `SolidAngle`, `Frequency`, `AngularVelocity`, `AngularAcceleration`, `Force`, `FrictionForce`, `Momentum`, `Impulse`, `AngularMomentum`, `Torque`, `Precession`, `Work`, `Power`, `Energy`, `KineticEnergy`, `PotentialEnergy`, `Density`, `Volume`, `CenterOfMass`, `CenterOfGravity`, `MomentOfInertia`, `InertiaTensor`, `RadiusOfGyration`, `ReducedMass` |
| **`SPhysics.Mechanics.Collisions`** | `ElasticCollision`, `InelasticCollision`, `Restitution`, `Bounce` |
| **`SPhysics.Gravitation`** | `Gravity`, `GravitationalForce`, `GravitationalIntensity`, `GravitationalPotential`, `GravitationalEnergy` |
| **`SPhysics.CelestialMechanics`** | `Barycenter`, `EscapeVelocity`, `MeanAnomaly`, `MeanMotion`, `OrbitalEccentricity`, `OrbitalPeriod`, `SemiMajorAxis`, `TrueAnomaly`, `OrbitalVelocity`, `HillSphere`, `SphereOfInfluence`, `RocheLimit`, `EccentricAnomaly`, `OrbitalStateVectors`, `MeanLongitude`, `OrbitalElements`, `SpecificOrbitalEnergy`, `SpecificAngularMomentum`, `Apsis`, `SemiLatusRectum`, `OrbitalRadius`, `FlightPathAngle`, `EccentricityVector`, `TimeOfFlight`, `MassFunction`, `TidalLockingTime`, `HyperbolicAnomaly`, `ParabolicAnomaly`, `ExcessVelocity`, `CharacteristicEnergy`, `TurnAngle`, `ImpactParameter`, `UniversalAnomaly`, `LagrangeCoefficients`, `DeltaV`, `LagrangePoint`, `JacobiConstant` |
| **`SPhysics.Fluids`** | `Pressure`, `DragForce`, `BuoyantForce`, `ReynoldsNumber`, `SpeedOfSound`; the fluid members of mechanics stay on their quantity, `Velocity.Terminal`, `Velocity.Torricelli` |
| **`SPhysics.Thermodynamics`** | `Temperature`, `AmountOfSubstance`, `NumberDensity`, `MeanFreePath`, `Heat`, `ThermalRadiation`, `BoilingPoint`, `MeltingPoint`, `VaporPressure`, `ScaleHeight`, `LapseRate`, `JeansParameter`, `JeansEscape` |
| **`SPhysics.Radiation`** | `AbsorbedDose`, `Irradiance`, `LuminousIntensity`, `OpticalDepth`, `Transmittance` |
| **`SPhysics.Electromagnetism`** | `ElectricCurrent` |
| **`SPhysics.Simulation`** | `NBodyGravity`, `NBodyIrradiance`, `VelocityVerlet` |
