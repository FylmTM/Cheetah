# Vehicles

Cars in namespace `Vehicles`: a `Box3D.Body` with a `Vehicle` on it, driven by an engine force, a steering angle and a
brake, and a `VehicleWheel` for each wheel. It's Bullet's raycast vehicle, which Godot's `VehicleBody3D` and
`VehicleWheel3D` are, with their settings and their numbers.

```sh
purr add vehicles
```

`DriveCar` drives one by its pedals (`CarPedals`: throttle, steer, brake, handbrake) and what a designer sets
(`CarSettings`: top speed, acceleration, steering angles, anti-roll, downforce). Godot's `PurrCar` is that.

`vehicles.purr` says what each of its parts does.
