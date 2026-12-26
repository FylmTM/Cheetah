#pragma once

#include "CoreMinimal.h"
#include "PurrBody.h"
#include "PurrCharacterMovement.h"
#include "Planar.generated.h"

// A 2D game as Unreal has them: characters and bodies kept in the XZ plane, each in a plane of its own (C09)
UCLASS()
class APlanar : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() TObjectPtr<UPurrCharacterMovement> Movement;
	UPROPERTY() int32 Lane = 0;
	UPROPERTY() FVector Way;
	UPROPERTY() FVector Thrown;
	UPROPERTY() float Began = 0;
	UPROPERTY() float Out = 0; // How far out of its plane it has been

	SIMULATE() void Think()
	{
		if (Match::Tick() == 0) Began = GetActorLocation().Y;
		if (Match::Tick() >= 10) Movement->AddMovementInput(Way);
		if (Match::Tick() == 10 && !Thrown.IsZero()) Movement->Launch(Thrown);
		Out = FMath::Max(Out, FMath::Abs(GetActorLocation().Y - Began));
		if (Match::Tick() == 120) UE_LOG(LogTemp, Display, TEXT("%d walked to %.0f, %.2f out of its plane, at %.0f a second across it"), Lane, GetActorLocation().X, Out, FMath::Abs(Movement->Velocity.Y));
	}
};

// What the physics moves, told of what it touches
UCLASS()
class APlanarBody : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrBodyComponent> Body;
	UPROPERTY() int32 Lane = 0;
	UPROPERTY() FVector Kick;
	UPROPERTY() float Began = 0;
	UPROPERTY() float Out = 0;
	UPROPERTY() int32 Entered = 0;
	UPROPERTY() int32 Left = 0;
	UPROPERTY() int32 Swings = 0;

	SIMULATE() void Step()
	{
		if (Match::Tick() == 0) Began = GetActorLocation().Y;
		if (Match::Tick() == 10 && !Kick.IsZero()) Body->AddImpulse(Kick, true);
		Out = FMath::Max(Out, FMath::Abs(GetActorLocation().Y - Began));
		if (GetActorLocation().X > 100) Swings = 1;
		if (Match::Tick() != 120) return;
		FHitResult Hit;
		const FVector At = GetActorLocation();
		const bool bUnder = Match::LineTrace(Hit, At, At - FVector(0, 0, 60), this);
		UE_LOG(LogTemp, Display, TEXT("%d is at %.0f, %.0f high, %.2f out of its plane, on something %d, entered %d, left %d, swung past %d"), Lane, At.X, At.Z, Out, bUnder, Entered, Left, Swings);
	}
	ON(Touched) void Enter(const FTouched& Touch) { if (Touch.bSensor) Entered++; }
	ON(Parted) void Leave(const FParted& Touch) { if (Touch.bSensor) Left++; }
};
