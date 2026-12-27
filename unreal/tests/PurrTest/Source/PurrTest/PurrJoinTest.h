#pragma once

#include "MatchAuthenticator.h"
#include "PurrMatch.h"
#include "PurrJoinTest.generated.h"

/** Lets in who says "sesame". Both halves answer some frames after they're asked, as a request over the network would. */
UCLASS()
class UWordAuthenticator : public UMatchAuthenticator
{
	GENERATED_BODY()

public:
	virtual void GetClientPayload_Implementation() override;
	virtual void ValidateClientPayload_Implementation(const FString& Payload, FJoiningPlayer Player) override;

	static FString Word;   // What this machine's player says. Empty: it has nothing to say
	static int32 Let, Not; // Checked so far
};

/** Plays the match until Done says so. False once Seconds of the clock are over. */
bool Until(UPurrMatch* Match, double Seconds, TFunctionRef<bool()> Done);

/** Hears what becomes of the session, and how an Open Match or a Join Match node went, in words and in order. */
UCLASS()
class UPurrLobby : public UObject
{
	GENERATED_BODY()

public:
	/** Till this one is let go of. */
	void Follow(UPurrMatch* InMatch);
	FPurrSessionDone Awaits();
	bool Has(const FString& Line) const { return Said.Contains(Line); }

	UFUNCTION()
	void Connected();
	UFUNCTION()
	void Gone(EPurrDisconnectReason Reason, const FString& Message) { Say(FString::Printf(TEXT("gone %d"), int32(Reason))); }
	UFUNCTION()
	void Room(const FString& Code) { Say(TEXT("room ") + Code); }
	UFUNCTION()
	void Joined(FPlayerID Player) { Say(FString::Printf(TEXT("joined %d"), Player.Number)); }
	UFUNCTION()
	void Left(FPlayerID Player) { Say(FString::Printf(TEXT("left %d"), Player.Number)); }
	UFUNCTION()
	void Host(bool bHere) { Say(bHere ? TEXT("host here") : TEXT("host elsewhere")); }
	UFUNCTION()
	void NodeWell(const FString& Code, EPurrDisconnectReason Reason, const FString& Message) { Say(TEXT("node ") + Code); }
	UFUNCTION()
	void NodeFailed(const FString& Code, EPurrDisconnectReason Reason, const FString& Message) { Say(TEXT("node failed: ") + Message); }

	void Say(const FString& Line);

	TArray<FString> Said;
	TOptional<FPurrSessionResult> Result; // The last Awaits' own

private:
	TWeakObjectPtr<UPurrMatch> Match;
};

/** Hears why a match ended. */
UCLASS()
class UPurrListener : public UObject
{
	GENERATED_BODY()

public:
	UFUNCTION()
	void Hear(EPurrDisconnectReason Reason, const FString& Message);

	TArray<TPair<EPurrDisconnectReason, FString>> Heard;
};
