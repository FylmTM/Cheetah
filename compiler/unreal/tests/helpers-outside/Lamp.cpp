#include "Lamp.h"

void ULampWidget::Look(AActor* Hit)
{
	if (auto* Struck = Cast<ALamp>(Hit)) Struck->Use();
	Cast<ALamp>(Hit)->Trim();
	if (Lamp->IsLow()) Lamp->Glow();
	GetWorld()->GetTimerManager().SetTimerForNextTick(Lamp, &ALamp::Refill);
}

void ULampWidget::Other()
{
	FShelf* Lamp = Shelf();
	Lamp->Refill();
}
