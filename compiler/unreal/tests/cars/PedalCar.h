#pragma once

#include "CoreMinimal.h"
#include "Simulated.h"
#include "PurrBody.h"
#include "PurrCar.h"
#include "PurrWheel.h"
#include "PedalCar.generated.h"

// A car driven by its pedals (UPurrCarComponent)
UCLASS()
class APedalCar : public ASimulatedActor
{
	GENERATED_BODY()
public:
	APedalCar();
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrBodyComponent> Body;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrWheelComponent> FrontLeft;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrWheelComponent> FrontRight;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrWheelComponent> RearLeft;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrWheelComponent> RearRight;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrCarComponent> Car;
	UPROPERTY() int32 Ticks = 0;

	SIMULATE() void Drive();
	SIMULATE(After = Stages::Physics) void Say();
	float Load() const;
	virtual void Tick(float DeltaSeconds) override;
	float ShownSpeed = 0; // This machine's
};

// Another Actor, which finds the car's pedals and sets how it is
UCLASS()
class ATuner : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() TObjectPtr<APedalCar> Racer;
	ON(Spawned) void Tune();
};
