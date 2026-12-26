#pragma once
#include "CoreMinimal.h"
#include "Simulated.h"

USTRUCT()
struct FRig : public FMatchInput
{
	GENERATED_BODY()
	UPROPERTY(meta = (Precision = 0.5)) FTrackedTransform Head;
	UPROPERTY(meta = (Precision)) FTrackedTransform Hand;
	UPROPERTY(meta = (Precision = 0.01)) float Yaw = 0;
};

UCLASS()
class AAvatar : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() FVector Eye;
	SIMULATE(WithOwner) void Follow(const FRig& In)
	{
		Eye = In.Head.Position;
		Eye.X = In.Hand.Location.X + In.Yaw;
	}
};
