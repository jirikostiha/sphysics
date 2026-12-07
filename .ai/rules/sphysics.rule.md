---
name: sphysics
description: "SPhysics rules: static classes only, empty readonly structs that group the formulas of a body, FromX names over Eval, and namespaces by area of physics. Always in force in this repository."
load: always
applyTo: "**"
---

# SPhysics Rules

Always in force in this repository.

## SPH-01 · Static classes only

This project can only contain static classes and no instance classes. The one exception is an empty
`readonly struct` that groups formulas of a body under a C# 14 static extension property, so that
`Sphere.Region.MomentOfInertia.FromMass(m, r)` reads like the geometry of SMath. Such a struct has no
fields and no state.

## SPH-02 · Formulas of a body belong to its shape

A formula that relates to a body is an extension of the SMath shape the body is made of, never a
class of its own: a solid ball extends `Sphere.Region`, a disc `Circle.Region`. Geometry, such as an
area or a volume, stays in SMath and is reused, not repeated.

## SPH-03 · Methods are named by their input

A formula is named `FromX` after the quantity X it computes from, `Velocity.FromMomentum(p, m)`, never the
generic `Eval`. A variant of the quantity takes an adjective instead, `KineticEnergy.Linear`, `Force.Centripetal`,
and a sum over spans of bodies `Total`.

## SPH-04 · Namespaces are areas of physics

A type lives in the namespace of its area of physics, and its file in the folder of the same path:
`SPhysics.Mechanics`, `SPhysics.Mechanics.Collisions`, `SPhysics.Gravitation`, `SPhysics.CelestialMechanics`,
`SPhysics.Fluids`, `SPhysics.Thermodynamics`, `SPhysics.Radiation`, `SPhysics.Electromagnetism`, `SPhysics.Simulation`.
The tests mirror it under `SPhysics.Tests.<Area>`.

- A quantity has exactly one home. A formula of another area stays on its quantity, `Velocity.Terminal` in
  `Mechanics`, rather than a second `Velocity` class elsewhere.
- The root `SPhysics` holds only what every user needs: the physical constants and the formulas of bodies
  (SPH-02), so `using SPhysics;` brings `Sphere.Region.MomentOfInertia`.
- `Simulation` holds batch kernels over spans of bodies, not single formulas.
- A new area becomes a namespace when its types are used on their own; a sub-namespace only for a task
  that is used on its own, as `Collisions` is.
