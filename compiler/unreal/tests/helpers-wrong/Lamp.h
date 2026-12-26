#pragma once
#include "Simulated.h"

// Simulated code calls helpers that have what's this machine's: each call is the error, and none of the helper's lines
UCLASS()
class ALamp : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() int32 Oil = 5;
	UPROPERTY() TObjectPtr<UStaticMeshComponent> Glass;
	UPROPERTY() TObjectPtr<USoundBase> Hiss;
	UPROPERTY() TObjectPtr<UPointLightComponent> Bulb;
	UPROPERTY() TObjectPtr<ALamp> Next;
	float Shine = 0;

	SIMULATE() void Burn();

	void Glow() { Shine = 1; Shine += Oil; }
	void Hide() { Glass->SetVisibility(false); }
	void Dark() { Bulb->SetVisibility(false); }
	void Play() { UGameplayStatics::PlaySoundAtLocation(this, Hiss, GetActorLocation()); }
	float Bright() const { return Shine; }
	static void Dim(ALamp* Of) { Of->Shine = 0; }

	// Neither by its own lines, so what calls it is where the two meet
	void Show() { Glow(); }
	// The match's by its own, so its call of Glow is
	void Use() { Oil--; Glow(); }
	// Both by its own lines, which nothing calls
	void Douse() { Oil = 0; Bulb->SetVisibility(false); }
	// ...and one that is called
	void Hit()
	{
		Oil -= 2;
		Shine = 0;
		Shine = 2;
	}
};
