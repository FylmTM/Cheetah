#pragma once

#include "CoreMinimal.h"
#include "Components/BoxComponent.h"
#include "Simulated.h"
#include "Shown.generated.h"

// What this machine runs sizes nothing of what the match has. Where a component is seen on its Actor is its own
UCLASS()
class AShip : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY(VisibleAnywhere) UBoxComponent* Shield;
	UPROPERTY(VisibleAnywhere) UBoxComponent* Hull;
	SIMULATE() void Step() { Shield->SetBoxExtent(FVector(50)); }
	virtual void Tick(float DeltaTime) override
	{
		Hull->SetBoxExtent(FVector(20));
		Shield->SetRelativeLocation(FVector(0, 0, 5));
		Shield->SetBoxExtent(FVector(20));
	}
};
