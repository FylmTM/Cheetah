#pragma once
#include "Simulated.h"

// A class that isn't simulated calls helpers that change the match: each call is the error
UCLASS()
class ALamp : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() int32 Oil = 5;
	float Shine = 0;

	SIMULATE() void Burn() { Use(); }
	void Use() { Oil--; }
	void Refill() { Oil = 100; }
	void Trim() { Refill(); }
	void Glow() { Shine = 1; }
	bool IsLow() const { return Oil < 2; }
};

UCLASS()
class ULampWidget : public UUserWidget
{
	GENERATED_BODY()
public:
	UPROPERTY() TObjectPtr<ALamp> Lamp;
	UFUNCTION() void Clicked() { Lamp->Refill(); }
	void Look(AActor* Hit);
	void Other();
};
