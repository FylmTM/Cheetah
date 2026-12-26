#include "Lamp.h"

void ALamp::Burn()
{
	Use(Twice(1));
	if (IsLow()) Flash();
}

void ALamp::Fill(int32 By) { Oil += Twice(By); }
void ALamp::Flash() { Glow(1); }

void ALamp::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);
	Glow(IsLow() ? -DeltaTime : Twice(1) * DeltaTime);
}
