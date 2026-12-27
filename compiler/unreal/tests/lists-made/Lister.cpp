#include "Lister.h"

void ALister::Finds()
{
	if (TArray<int32>{ 1, 2 }.Contains(Hp)) UE_LOG(LogTemp, Display, TEXT("hp is one of them"));
	if (!TArray<int32>({ 1, 3 }).Contains(Hp)) UE_LOG(LogTemp, Display, TEXT("hp is none of them"));
	if (TArray<EMood>{ EMood::Chase, EMood::Rest }.Contains(Mood)) UE_LOG(LogTemp, Display, TEXT("busy"));
	if (TArray<FString>{ TEXT("red"), TEXT("blue") }.Contains(Team)) UE_LOG(LogTemp, Display, TEXT("a team"));
	if (TArray<ALister*>{ Rival, this }.Contains(this)) UE_LOG(LogTemp, Display, TEXT("itself"));
	if (TArray<int32>{ 10, 2 }.Find(Hp) == 1) UE_LOG(LogTemp, Display, TEXT("the second"));
	if (TSet<int32>{ 1, 2 }.Contains(Hp)) UE_LOG(LogTemp, Display, TEXT("in the set"));
	if (TMap<int32, FString>{ { 2, TEXT("two") } }.Contains(Hp)) UE_LOG(LogTemp, Display, TEXT("in the map"));

	// Its type is what's written, not what its values are
	if (TArray<float>{ 1, 2 }.Contains(Half * 4)) UE_LOG(LogTemp, Display, TEXT("a float's"));
	if (TArray<int64>{ 1, 2 }.Contains(Big)) UE_LOG(LogTemp, Display, TEXT("an int64's"));
	if (TSet<int64>{ 1, 2 }.Contains(Big)) UE_LOG(LogTemp, Display, TEXT("an int64's set"));
	if (TArray<uint8>{ 1, 2 }.Contains(Small)) UE_LOG(LogTemp, Display, TEXT("a uint8's"));
	if (TArray<int32>{ Small }.Contains(Hp)) UE_LOG(LogTemp, Display, TEXT("an int32 of a uint8"));
}

void ALister::Reads()
{
	UE_LOG(LogTemp, Display, TEXT("%d of %d"), TArray<int32>{ 10, 20, 30 }[Hp], TArray<int32>{ 10, 20, 30 }.Num());
	Half = TArray<float>{ 1, 2 }[0] / 2;
	UE_LOG(LogTemp, Display, TEXT("half is %.2f"), Half);
	Half = TArray<float>{ 1, 2.5 }[0] / 4;
	UE_LOG(LogTemp, Display, TEXT("a quarter is %.2f"), Half);
	Half = TMap<int32, float>{ { 1, 1 }, { 2, 3 } }[Hp] / 2;
	UE_LOG(LogTemp, Display, TEXT("the map's is %.2f"), Half);
	Wide = TArray<double>{ 1.5f, 3 }[1] / 2;
	UE_LOG(LogTemp, Display, TEXT("wide is %.2f"), Wide);
	Wide = TArray<double>{ 1, 2.5 }[0] / 2;
	UE_LOG(LogTemp, Display, TEXT("wide is %.2f"), Wide);
	Big = TArray<int64>{ 1, 2 }[0] << 40;
	UE_LOG(LogTemp, Display, TEXT("big is %lld"), Big);

	// A place's type is said there already
	TArray<float> Kept = { 1, 2 };
	UE_LOG(LogTemp, Display, TEXT("kept is %.2f"), Kept[0] / 2);
}

void ALister::Walks()
{
	for (int32 One : TArray<int32>{ 4, 5 }) Hp += One;
	for (float One : TArray<float>{ 1, 2 }) UE_LOG(LogTemp, Display, TEXT("each half is %.2f"), One / 2);
	int32 Rounds = 0;
	while (TArray<int32>{ 11, 12, 13 }.Contains(Hp))
	{
		Hp++;
		Rounds++;
	}
	UE_LOG(LogTemp, Display, TEXT("%d rounds, hp %d, %d"), Rounds, Hp, TArray<int32>{ 13, 14 }.Contains(Hp) ? 1 : 0);
}
