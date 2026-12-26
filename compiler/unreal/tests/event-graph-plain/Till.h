// What Blueprints that aren't simulated do, as the plugin writes it (PurrGraphShown.cpp): each line that isn't fine is refused
#pragma once

#include "Simulated.h"

UCLASS()
class ATill : public ASimulatedActor
{
	GENERATED_BODY()
public:
	UPROPERTY() int32 Coins = 10;
	float Shine = 0;

	SIMULATE() void Count() { Spend(); }
	COMMAND(WithSender) void Ask(FPlayerID Sender) { Coins++; }
	void Spend() { Coins--; }
	void Glow() { Shine = 1; }
	int32 Left() const { return Coins; }
};

class UPurrPlainGraphs : public UObject
{
	void PurrEventGraph()
	{
		ATill* It1 = nullptr; It1->Coins = 0;
		ATill* It2 = nullptr; It2->Spend();
		ATill* It3 = nullptr; It3->SetActorLocation();
		ATill* It4 = nullptr; It4->Destroy();
		// Fine: a command, which a Blueprint's call sends, what is this machine's, and what only reads
		ATill* It5 = nullptr; It5->Ask();
		ATill* It6 = nullptr; It6->Shine = 0;
		ATill* It7 = nullptr; It7->Glow();
		ATill* It8 = nullptr; It8->Left();
	}
};
