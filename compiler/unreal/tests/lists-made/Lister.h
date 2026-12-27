#pragma once

#include "CoreMinimal.h"
#include "Simulated.h"
#include "Lister.generated.h"

UENUM()
enum class EMood : uint8 { Wander, Chase = 3, Rest };

// A list, a set or a map read where it's made, with no name of its own: TArray<int32>{ 1, 2 }.Contains(Hp)
UCLASS()
class ALister : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() int32 Hp = 2;
	UPROPERTY() float Half = 0.5f;
	UPROPERTY() int64 Big = 2;
	UPROPERTY() double Wide = 2;
	UPROPERTY() uint8 Small = 2;
	UPROPERTY() EMood Mood = EMood::Chase;
	UPROPERTY() FString Team = TEXT("red");
	UPROPERTY() TObjectPtr<ALister> Rival;
	UPROPERTY() bool bSaid = false;

	SIMULATE() void Step()
	{
		if (bSaid) return;
		bSaid = true;
		Finds();
		Reads();
		Walks();
	}

	void Finds();
	void Reads();
	void Walks();
};
