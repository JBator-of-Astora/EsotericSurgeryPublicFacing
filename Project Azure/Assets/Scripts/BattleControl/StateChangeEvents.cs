using System;

public static class StateChangeEvents
{

    // The idea behind this is that sometimes control will need to be passed to certain scripts to do things while not stopping the main thread. I use events to do this. This class contains all events for passing between states, and what those states are.

    // TURN START STUFF

    // PASSING TO StatusEffectHolder for starting turn and back to battle controller.
    // The original event for passing to the holder is in StatusEffect. Don't want to do all the refactoring if it is not going to change much.
    public static Action endTurnStart;

    // Going to next startTurn event in statusEffect holder
    public static Action nextTurnStart;
}
