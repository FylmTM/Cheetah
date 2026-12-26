#pragma once

#include "CoreMinimal.h"
#include "Components/BoxComponent.h"
#include "Components/CapsuleComponent.h"
#include "Components/SphereComponent.h"
#include "Simulated.h"
#include "Wrong.generated.h"

UCLASS()
class AWrong : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() TObjectPtr<UBoxComponent> Box;
	UPROPERTY() TObjectPtr<UPrimitiveComponent> Shield;
	UPROPERTY() TObjectPtr<UCapsuleComponent> Capsule;
	UPROPERTY() int32 Whole = 0;
	SIMULATE() void Sizes();
};
