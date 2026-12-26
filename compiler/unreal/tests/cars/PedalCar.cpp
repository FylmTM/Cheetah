#include "PedalCar.h"
#include "Components/BoxComponent.h"

APedalCar::APedalCar()
{
	PrimaryActorTick.bCanEverTick = true;
	UBoxComponent* Box = CreateDefaultSubobject<UBoxComponent>(TEXT("Box"));
	Box->SetBoxExtent(FVector(200, 90, 10));
	Box->SetCollisionProfileName(TEXT("BlockAllDynamic"));
	RootComponent = Box;
	Body = CreateDefaultSubobject<UPurrBodyComponent>(TEXT("Body"));
	Body->Mass = 1500;
	Car = CreateDefaultSubobject<UPurrCarComponent>(TEXT("Car"));
	Car->TopSpeed = 1500;
	FrontLeft = CreateDefaultSubobject<UPurrWheelComponent>(TEXT("FrontLeft"));
	FrontRight = CreateDefaultSubobject<UPurrWheelComponent>(TEXT("FrontRight"));
	RearLeft = CreateDefaultSubobject<UPurrWheelComponent>(TEXT("RearLeft"));
	RearRight = CreateDefaultSubobject<UPurrWheelComponent>(TEXT("RearRight"));
	UPurrWheelComponent* const All[] = { FrontLeft, FrontRight, RearLeft, RearRight };
	for (int32 i = 0; i < 4; i++)
	{
		All[i]->SetupAttachment(RootComponent);
		All[i]->SetRelativeLocation(FVector(i < 2 ? 130 : -130, i % 2 ? 80 : -80, -30));
		All[i]->WheelRadius = 35;
	}
}

void APedalCar::Drive()
{
	Ticks++;
	Car->Throttle = Ticks > 30 && Ticks <= 150 ? 1 : 0;
	Car->Steer = Ticks > 90 && Ticks <= 120 ? 1 : 0;
	Car->bHandbrake = Ticks > 150 && Ticks <= 160;
	Car->Brake = Ticks > 160 && Ticks <= 290 ? 1 : 0;
	if (Ticks > 290) Car->Throttle = -1;
}

float APedalCar::Load() const
{
	return FrontLeft->GetGroundForce() + FrontRight->GetGroundForce() + RearLeft->GetGroundForce() + RearRight->GetGroundForce();
}

void APedalCar::Say()
{
	if (Ticks == 1) UE_LOG(LogTemp, Display, TEXT("it goes up to %.0f, and brakes by %.0f"), Car->TopSpeed, Car->BrakeForce);
	if (Ticks == 30) UE_LOG(LogTemp, Display, TEXT("it stands at %.0f, going %.0f"), GetActorLocation().Z, FMath::Abs(Car->Speed));
	if (Ticks == 31) UE_LOG(LogTemp, Display, TEXT("its rear wheels push it %d, and its front ones don't %d"), RearLeft->GetDriveTorque() > 100, FrontLeft->GetDriveTorque() == 0);
	if (Ticks == 90) UE_LOG(LogTemp, Display, TEXT("a second later it goes at %.0f, as its body does %d"), Car->Speed, FMath::Abs(Body->GetPhysicsLinearVelocity().X - Car->Speed) < 1);
	if (Ticks == 120) UE_LOG(LogTemp, Display, TEXT("steered right %d, by its front wheels alone %d"), GetActorLocation().Y > 20 && GetActorRotation().Yaw > 5, FrontLeft->GetSteerAngle() > 5 && RearLeft->GetSteerAngle() == 0);
	if (Ticks == 150) UE_LOG(LogTemp, Display, TEXT("near its top speed at %.0f, pressed down by more than it weighs %d"), Car->Speed, Load() > 1500 * 9.8f * 1.1f);
	if (Ticks == 155) UE_LOG(LogTemp, Display, TEXT("the handbrake locks its rear wheels %d, and leaves its front ones %d"), RearLeft->GetBrakeTorque() > 1000, FrontLeft->GetBrakeTorque() < 1000);
	if (Ticks == 290) UE_LOG(LogTemp, Display, TEXT("braked to %.0f"), FMath::Abs(Car->Speed));
	if (Ticks == 440) UE_LOG(LogTemp, Display, TEXT("and goes back at %.0f"), -Car->Speed);
}

void APedalCar::Tick(float DeltaSeconds)
{
	Super::Tick(DeltaSeconds);
	ShownSpeed = Car->Speed;
}

void ATuner::Tune()
{
	UPurrCarComponent* Its = Racer->FindComponentByClass<UPurrCarComponent>();
	Its->ReverseSpeed = 500;
	Racer->Car->BrakeForce = 800;
	if (Its->Drive == EPurrCarDrive::Rear) UE_LOG(LogTemp, Display, TEXT("it's driven by its rear"));
}
