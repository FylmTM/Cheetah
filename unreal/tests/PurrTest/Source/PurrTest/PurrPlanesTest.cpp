// A 2D game as Unreal has them: the project's Default Degrees of Freedom hold its bodies in a plane, and
// the ground is a Paper2D sprite's collision

#include "Components/BoxComponent.h"
#include "Components/CapsuleComponent.h"
#include "Engine/SCS_Node.h"
#include "Engine/SimpleConstructionScript.h"
#include "PaperSprite.h"
#include "PaperSpriteActor.h"
#include "PaperSpriteComponent.h"
#include "PaperTileMap.h"
#include "PaperTileMapComponent.h"
#include "PhysicsEngine/BodySetup.h"
#include "PhysicsEngine/PhysicsSettings.h"
#include "PurrBody.h"
#include "PurrBuild.h"
#include "PurrCharacterMovement.h"
#include "PurrDrawing.h"
#include "PurrMatch.h"
#include "PurrTestCheck.h"

namespace
{
	UClass* Crate(const TCHAR* Name, EPurrPlane Plane)
	{
		FDrawing Drawn(Name, ASimulatedActor::StaticClass());
		USimpleConstructionScript* Parts = Drawn.Blueprint->SimpleConstructionScript;
		USCS_Node* Box = Parts->CreateNode(UBoxComponent::StaticClass(), TEXT("Box"));
		CastChecked<UBoxComponent>(Box->ComponentTemplate)->SetBoxExtent(FVector(50));
		CastChecked<UBoxComponent>(Box->ComponentTemplate)->SetCollisionProfileName(TEXT("PhysicsActor"));
		Parts->AddNode(Box);
		USCS_Node* Body = Parts->CreateNode(UPurrBodyComponent::StaticClass(), TEXT("Body"));
		CastChecked<UPurrBodyComponent>(Body->ComponentTemplate)->Plane = Plane;
		Parts->AddNode(Body);
		return Drawn.Compile();
	}

	// Told to walk along x and out of the plane at once, every tick
	UClass* Walker(const TCHAR* Name, bool bHeld)
	{
		FDrawing Drawn(Name, ASimulatedActor::StaticClass());
		USimpleConstructionScript* Parts = Drawn.Blueprint->SimpleConstructionScript;
		USCS_Node* Capsule = Parts->CreateNode(UCapsuleComponent::StaticClass(), TEXT("Capsule"));
		CastChecked<UCapsuleComponent>(Capsule->ComponentTemplate)->SetCapsuleSize(34, 88);
		CastChecked<UCapsuleComponent>(Capsule->ComponentTemplate)->SetCollisionProfileName(TEXT("Pawn"));
		Parts->AddNode(Capsule);
		USCS_Node* Movement = Parts->CreateNode(UPurrCharacterMovement::StaticClass(), TEXT("Movement"));
		CastChecked<UPurrCharacterMovement>(Movement->ComponentTemplate)->bConstrainToPlane = bHeld;
		Parts->AddNode(Movement);
		Drawn.Compile();
		UEdGraphNode* Walk = Drawn.Call(UPurrCharacterMovement::StaticClass(), TEXT("AddMovementInput"));
		Drawn.Wire(Drawn.Get(TEXT("Movement")), TEXT("Movement"), Walk, TEXT("self"));
		Drawn.Say(Walk, TEXT("Direction"), TEXT("1,0.3,0"));
		Drawn.Then(Drawn.Event(TEXT("SimulatedTick")), Walk);
		return Drawn.Compile();
	}
}

void CheckPlanes(UPurrMatch* Match, UWorld* World)
{
	UPhysicsSettings* Settings = GetMutableDefault<UPhysicsSettings>();
	const TEnumAsByte<ESettingsDOF::Type> Was = Settings->DefaultDegreesOfFreedom;
	Settings->DefaultDegreesOfFreedom = ESettingsDOF::XZPlane;

	// 40 m of ground, its top at 0
	UPaperSprite* Sprite = NewObject<UPaperSprite>(GetTransientPackage());
	Sprite->BodySetup = NewObject<UBodySetup>(Sprite);
	Sprite->BodySetup->AggGeom.BoxElems.Add(FKBoxElem(4000, 4000, 100));
	APaperSpriteActor* Ground = World->SpawnActor<APaperSpriteActor>(FVector(0, 0, -50), FRotator::ZeroRotator);
	Ground->GetRenderComponent()->SetMobility(EComponentMobility::Movable);
	Ground->GetRenderComponent()->SetSprite(Sprite);
	Ground->GetRenderComponent()->SetCollisionProfileName(TEXT("BlockAll"));

	// Each falls on a corner, tipped both ways: in the plane, by its pitch, and out of it, by its roll
	const FRotator Tipped(20, 0, 25);
	ASimulatedActor* Held = World->SpawnActor<ASimulatedActor>(Crate(TEXT("BP_HeldCrate"), EPurrPlane::Project), FVector(0, 0, 150), Tipped);
	ASimulatedActor* Free = World->SpawnActor<ASimulatedActor>(Crate(TEXT("BP_FreeCrate"), EPurrPlane::None), FVector(1000, 0, 150), Tipped);
	// A tile map's collision is ground too, and a wall stands askew on it: one walker is held to its plane, one isn't
	UPaperTileMap* Tiles = NewObject<UPaperTileMap>(GetTransientPackage());
	Tiles->BodySetup = NewObject<UBodySetup>(Tiles);
	Tiles->BodySetup->AggGeom.BoxElems.Add(FKBoxElem(4000, 4000, 100));
	AActor* Map = World->SpawnActor<AActor>();
	UPaperTileMapComponent* Shown = NewObject<UPaperTileMapComponent>(Map);
	Shown->SetMobility(EComponentMobility::Movable);
	Map->SetRootComponent(Shown);
	Shown->RegisterComponent();
	Shown->SetTileMap(Tiles);
	Shown->SetCollisionProfileName(TEXT("BlockAll"));
	Map->SetActorLocation(FVector(0, 10000, -50));
	AActor* Wall = World->SpawnActor<AActor>();
	UBoxComponent* Stops = NewObject<UBoxComponent>(Wall);
	Stops->SetMobility(EComponentMobility::Movable);
	Wall->SetRootComponent(Stops);
	Stops->RegisterComponent();
	Stops->SetBoxExtent(FVector(10, 2000, 150));
	Stops->SetCollisionProfileName(TEXT("BlockAll"));
	Wall->SetActorLocationAndRotation(FVector(300, 10000, 150), FRotator(0, 50, 0));
	ASimulatedActor* Keeps = World->SpawnActor<ASimulatedActor>(Walker(TEXT("BP_HeldWalker"), true), FVector(0, 10000, 91), FRotator::ZeroRotator);
	ASimulatedActor* Strays = World->SpawnActor<ASimulatedActor>(Walker(TEXT("BP_FreeWalker"), false), FVector(0, 9500, 91), FRotator::ZeroRotator);
	double Left = 0;
	Check(FPurrBuild::Build(World) && Match->Start(FString()), TEXT("a level of a 2D project builds"));
	double Out = 0, Turned = 0;
	const FVector Across = Held->GetActorQuat().RotateVector(FVector::YAxisVector); // What turning in the plane leaves as far out of it
	for (int32 Frame = 0; Frame < 600 && Match->GetTick() < 240; Frame++)
	{
		Match->Advance(1 / 60.0f);
		Left = FMath::Max(Left, FMath::Abs(Keeps->GetActorLocation().Y - 10000));
		Out = FMath::Max(Out, FMath::Abs(Held->GetActorLocation().Y));
		Turned = FMath::Max(Turned, FMath::Abs(Held->GetActorQuat().RotateVector(FVector::YAxisVector).Y - Across.Y));
	}
	UE_LOG(LogTemp, Display, TEXT("PURR_TEST      held, it's at %s, %s, and was %.3f cm out of the plane and turned %.4f out of it. Free, it's at %s, %s"), *Held->GetActorLocation().ToString(), *Held->GetActorRotation().ToString(),
		Out, Turned, *Free->GetActorLocation().ToString(), *Free->GetActorRotation().ToString());
	Check(Held->GetActorLocation().Z < 120 && Held->GetActorLocation().Z > 30 && Free->GetActorLocation().Z > 30, TEXT("a sprite's collision is ground"));
	Check(Out < 0.1 && Turned < 0.01, TEXT("the project's plane holds a body: it doesn't leave it, and turns only within it"));
	Check(FMath::IsNearlyEqual(Free->GetActorLocation().Z, 50.0, 2.0) && FMath::Abs(Free->GetActorLocation().Y) > 1, TEXT("and one whose Plane is None is free of it"));
	UE_LOG(LogTemp, Display, TEXT("PURR_TEST      a walker held to its plane is at %s, and was %.3f cm out of it. One that isn't is at %s"), *Keeps->GetActorLocation().ToString(), Left, *Strays->GetActorLocation().ToString());
	Check(FMath::IsNearlyEqual(Keeps->GetActorLocation().Z, 90.0, 2.0), TEXT("a tile map's collision is ground"));
	Check(Left < 0.01 && FMath::IsNearlyEqual(Keeps->GetActorLocation().X, 228.0, 5.0), TEXT("Constrain to Plane keeps a character in its plane, and a wall that stands askew stops it"));
	Check(FMath::Abs(Strays->GetActorLocation().Y - 9500) > 50, TEXT("and one without it leaves"));
	Match->Stop();
	Settings->DefaultDegreesOfFreedom = Was;
	for (AActor* One : TArray<AActor*>{ Held, Free, Ground, Map, Wall, Keeps, Strays }) One->Destroy();
}
