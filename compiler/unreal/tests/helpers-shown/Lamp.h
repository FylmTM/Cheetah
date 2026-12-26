#pragma once
#include "Simulated.h"

USTRUCT()
struct FLit : public FMatchEvent
{
	GENERATED_BODY()
};

// This machine's code calls helpers that change the match: each call is the error, and none of the helper's lines
UCLASS()
class ALamp : public ASimulatedActor
{
	GENERATED_BODY()
public:
	ALamp();
	UPROPERTY() int32 Oil = 5;
	UPROPERTY() TArray<int32> Wicks;
	UPROPERTY() TObjectPtr<ALamp> Next;
	UPROPERTY() TObjectPtr<UStaticMeshComponent> Glass;
	FTimerHandle Later;
	float Shine = 0;

	SIMULATE() void Burn() { Use(); }
	void Use() { Oil--; Send(FLit()); }
	virtual void BeginPlay() override;
	virtual void Tick(float DeltaTime) override;
	virtual void EndPlay(const EEndPlayReason::Type Reason) override;
	ON(Lit, Local) UFUNCTION() void Heard(const FLit& Lit) { Refill(); }
	VIEW_CALL() UFUNCTION() void Flash() { Refill(); }

	void Refill() { Oil = 100; Wicks.Reset(); }
	void Trim() { Refill(); }
	void Move() { SetActorLocation(FVector::ZeroVector); }
	void Drop() { Destroy(); }
	UFUNCTION() void Struck() { Oil = 0; }
	void Glow() { Shine = 1; }

	// Both, whether or not anything calls them
	void Hit()
	{
		Oil -= 2;
		Shine = 0;
		Glass->SetVisibility(false);
	}
	void Break() { Glow(); Drop(); }

	// Both, by a component the match never holds
	UPROPERTY() TObjectPtr<UPointLightComponent> Bulb;
	void Douse() { Oil = 0; Bulb->SetVisibility(false); }
};
