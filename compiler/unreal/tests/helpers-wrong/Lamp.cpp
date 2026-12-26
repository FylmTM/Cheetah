#include "Lamp.h"

static void Sparkle(ALamp* Of) { Of->Shine = 3; }

void ALamp::Burn()
{
	Glow();
	Hide();
	Dark();
	Play();
	if (Bright() > 1) Oil = 0;
	Dim(this);
	Next->Glow();
	Sparkle(this);
	Show();
	Use();
	Hit();
}
