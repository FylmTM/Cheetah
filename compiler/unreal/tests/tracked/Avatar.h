#pragma once
#include "CoreMinimal.h"
#include "Simulated.h"

// A headset, hands and a foot in the player's input, each an FTrackedTransform: read, copied, made and kept
USTRUCT()
struct FHands
{
	GENERATED_BODY()
	UPROPERTY() FTrackedTransform Left;
	UPROPERTY(meta = (Precision = 0.001)) FTrackedTransform Right;
};

USTRUCT()
struct FRig : public FMatchInput
{
	GENERATED_BODY()
	UPROPERTY() FTrackedTransform Head;
	UPROPERTY() FHands Hands;
	UPROPERTY(meta = (DontExtrapolate, Precision = "0.01")) FTrackedTransform Foot;
	UPROPERTY() FVector2D Move = FVector2D::ZeroVector;
};

UCLASS()
class AAvatar : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() FVector Eye;
	UPROPERTY() FQuat Look = FQuat::Identity;
	UPROPERTY() FVector Right;
	UPROPERTY() FTrackedTransform Kept;

	SIMULATE(WithOwner) void Follow(const FRig& In)
	{
		Eye = InWorld(In.Head);
		Look = GetActorQuat() * In.Head.Rotation;
		Right = InWorld(In.Hands.Right);
		Kept = In.Hands.Left;
		Kept.Location.Z += 10;
		if (In.Move.X > 0) Kept = FTrackedTransform(In.Head.Location, In.Head.Rotation);
		else if (In.Move.Y > 0) Kept = FTrackedTransform(In.Foot.Location, FRotator(0, 90, 0));
	}

	FVector InWorld(const FTrackedTransform& Hand) const { return GetActorLocation() + GetActorQuat().RotateVector(Hand.Location); }
};
