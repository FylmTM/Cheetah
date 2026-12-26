#include "Wrong.h"

void AWrong::Sizes()
{
	Shield->SetBoxExtent(FVector(50));
	Box->SetSphereRadius(50);
	Box->SetBoxExtent();
	Box->SetBoxExtent(50.0f);
	Box->SetBoxExtend(FVector(50));
	Box->SetRelativeLocation(FVector(0, 0, 50), true);
	Box->SetRelativeScale3D(FVector(2));
	Capsule->GetUnscaledCapsuleSize(Whole, Whole);
	Capsule->SetCapsuleSize(50);
	UStaticMeshComponent* Mesh = Cast<UStaticMeshComponent>(Shield);
}
