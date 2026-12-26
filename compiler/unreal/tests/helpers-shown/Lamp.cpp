#include "Lamp.h"

ALamp::ALamp()
{
	Refill(); // What it starts with
	Glass->OnComponentHit.AddDynamic(this, &ALamp::Struck);
}

void ALamp::BeginPlay()
{
	Super::BeginPlay();
	GetWorldTimerManager().SetTimer(Later, this, &ALamp::Refill, 1.5f);
	GetWorldTimerManager().SetTimer(Later, this, &ALamp::Glow, 1.5f);
}

void ALamp::Tick(float DeltaTime)
{
	Glow();
	Use();
	Trim();
	Move();
	Drop();
	Next->Refill();
	Hit();
}

void ALamp::EndPlay(const EEndPlayReason::Type Reason)
{
	Oil = 0;
	Super::EndPlay(Reason);
}
