import { simulate, Simulated } from "@purrnet/cheetah";

enum Unsupported {
    Label = "red", // expect: PTS0001
    Fraction = 0.5, // expect: PTS0001
    TooLarge = 2147483648, // expect: PTS0001
    Random = Math.random(), // expect: PTS0001
}

export class BadValues extends Simulated {
    value: Unsupported = Unsupported.Label;
    caption = "";

    @simulate step() {
        this.caption = `Player ${this.owner}`; // expect: PTS0002
    }
}
