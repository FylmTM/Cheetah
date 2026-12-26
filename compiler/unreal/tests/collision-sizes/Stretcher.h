#pragma once

#include "CoreMinimal.h"
#include "Components/BoxComponent.h"
#include "Components/CapsuleComponent.h"
#include "Components/SphereComponent.h"
#include "Simulated.h"
#include "PurrBody.h"
#include "Stretcher.generated.h"

// A deck, a ball on it and a pill on the ball, each given another size and place by the code, and then the whole Actor another scale
UCLASS()
class AStretcher : public ASimulatedActor
{
	GENERATED_BODY()
public:
	AStretcher();
	UPROPERTY(VisibleAnywhere) TObjectPtr<UBoxComponent> Deck;
	UPROPERTY(VisibleAnywhere) TObjectPtr<USphereComponent> Ball;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UCapsuleComponent> Pill;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrBodyComponent> Body;
	UPROPERTY(VisibleAnywhere) TArray<TObjectPtr<UPrimitiveComponent>> All;
	UPROPERTY() bool bGrows = true;
	UPROPERTY() int32 Ticks = 0;
	SIMULATE() void Step();
	double Top(double X) const;
	UPROPERTY() FVector Seen; // From its place up, as the last line said of it
	void Say(const TCHAR* When);
};

// Ducks under a beam by its capsule's own size, and has it sized by another
UCLASS()
class ADucker : public ASimulatedActor
{
	GENERATED_BODY()
public:
	ADucker();
	UPROPERTY(VisibleAnywhere) TObjectPtr<UCapsuleComponent> Capsule;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrBodyComponent> Body;
	UPROPERTY() TObjectPtr<AStretcher> Other;
	UPROPERTY() int32 Ticks = 0;
	SIMULATE() void Step();
	static void Halve(UBoxComponent* Box) { if (Box) Box->SetBoxExtent(Box->GetUnscaledBoxExtent() * 0.5, false); }
};

// Its lid is given its size and its place as it spawns, before its Part is there
UCLASS()
class AHatchway : public ASimulatedActor
{
	GENERATED_BODY()
public:
	AHatchway();
	UPROPERTY(VisibleAnywhere) TObjectPtr<UBoxComponent> Rim;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UBoxComponent> Lid;
	UPROPERTY(VisibleAnywhere) TObjectPtr<UPurrBodyComponent> Body;
	UPROPERTY() int32 Ticks = 0;
	ON(EarlySpawned) void Begins();
	SIMULATE() void Step();
};
