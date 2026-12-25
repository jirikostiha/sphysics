# SPhysics API Reference

Welcome to the **SPhysics** API Reference.

SPhysics is designed around .NET generic math, offering allocation-free, static physical formulas and quantities.

## Namespaces

A namespace is an area of physics; a quantity lives in exactly one of them.

- **`SPhysics`**: Physical constants and the physics of bodies as members of the SMath shapes (`Sphere.Region.MomentOfInertia`), available with this one `using`.
- **`SPhysics.Mechanics`**: Kinematics, dynamics, energy and rigid bodies: length, mass, time, velocity, acceleration, jerk, angles, frequency, force, friction, momentum, impulse, angular momentum, torque, precession, work, power, energy, density, center of mass, moment and tensor of inertia, reduced mass.
- **`SPhysics.Mechanics.Collisions`**: Elastic and inelastic collisions, restitution and bounces off balls, segments, planes, boxes and triangles.
- **`SPhysics.Gravitation`**: Newtonian gravity: gravity, gravitational force, intensity, potential and energy.
- **`SPhysics.CelestialMechanics`**: Orbits on every conic: anomalies (mean, eccentric, true, hyperbolic, parabolic, universal), orbital elements and state vectors, propagation, apsides, orbital period, velocity and energy, flybys, Hill sphere, sphere of influence, Roche limit, binary mass function and tidal locking.
- **`SPhysics.Fluids`**: Pressure, drag, buoyancy, the Reynolds number and the speed of sound.
- **`SPhysics.Thermodynamics`**: Temperature, amount of substance, heat, thermal radiation, phase changes, gas kinetics and atmospheres.
- **`SPhysics.Radiation`**: Absorbed dose, irradiance, luminous intensity, optical depth and transmittance.
- **`SPhysics.Electromagnetism`**: Electric current.
- **`SPhysics.Simulation`**: Batch kernels over many bodies: N-body gravity and irradiance, velocity Verlet integration.

Select a namespace or type from the navigation tree on the left to view detailed member signatures and documentation comments.
