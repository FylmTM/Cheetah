#pragma once
#include "Simulated.h"

// Helpers, methods with no mark, that are each one thing: nothing is said of one, called or not
UCLASS()
class ALamp : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() int32 Oil = 5;
	UPROPERTY() TArray<int32> Wicks;
	UPROPERTY() TObjectPtr<UStaticMeshComponent> Glass;
	float Shine = 0;

	SIMULATE() void Burn();
	COMMAND(WithOwnership) void Fill(int32 By);
	VIEW_CALL() UFUNCTION() void Flash();
	virtual void Tick(float DeltaTime) override;

	// Neither: both sides call them
	static int32 Twice(int32 By) { return By * 2; }
	bool IsLow() const { return Oil < Twice(2); }

	// The match's, which simulated code calls
	void Use(int32 By) { Oil -= By; }

	// This machine's, which a VIEW_CALL and Tick call
	void Glow(float By) { Shine += By; }

	// Nothing calls these: the match's, this machine's, and one that calls another
	void Refill() { Oil = 100; }
	void Trim() { Wicks.Reset(); Refill(); SetActorLocation(FVector::ZeroVector); }
	void Drop() { Destroy(); }
	void Fade() { Shine = 0; Glass->SetVisibility(false); }
	void FadeAll() { Fade(); }
};
