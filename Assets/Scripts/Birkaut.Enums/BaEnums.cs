namespace Birkaut.Enums
{
    public enum State
    {
        Splash, Menu, CpPicker,
        Controls, Help, Settings,
        Editor, EditorCamp,
        InGame, PostLevel, GameOver,
        Highscores, Credits
    }

    public enum PlayArea { Fill, Square }

    public enum BatCardinal { N, W, S, E }

    public enum BatType { Normal, Small, Big, Cannon }
    public enum BlockType { Rect, Hex }

    public enum BlockEffect
    {
        X,           // Empty, no block. Used for level design.
        Normal,
        Normal2,
        Normal3,
        Unbreakable, // Won't break; does not count in finishing board conditions
        OneUp,       // Game effect - Add 1 try
        Flash,       // TODO: Game effect: Destroys neighbouring blocks 
        Cannon,      // TODO: Bat effect - can shoot blocks counting for hit. Limited ammo, no time duration
        Bigbat,         // Bat effect - double size bat. Time duration.
        Magnet,      // Bat effect - attract ball. Time duration.
        Sticky,      // TODO / WON'TDO? Bat effect - ball sticks on bat and can be launched again.
        Tinybat,      // Bat effect - half size bat. 
        Multiball,   // Ball effect - add 1 extra ball into play. No time duration, try lasts until all balls drain.
        Penetrator,  // Ball effect - goes thru blocks with 1hp remaining, bounces otherwise.
        Bigball
    }    // Ball effect - tripe size ball. Time duration + ends with loss of ball. 

    public enum EditorTool { Brush, Eraser, Dropper }

    public enum ControlType { Mouse, Gamepad, Keyboard1, Keyboard2 }

}