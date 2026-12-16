namespace OpusGrade.DailyCarry.Enums {

    /// <summary>
    /// Common enum definitions shared across projects.
    /// </summary>
    public static class EnumsLibrary { }

    public enum Response { No = 0, Yes = 1 }

    public enum ProcessStatus { Beginning = 0, Ongoing = 1, Ending = 2 }

    public enum Axes { X_Axis = 0, Y_Axis = 1, Z_Axis = 2 }

    public enum Orientation { Horizontal = 0, Vertical = 1 }

    public enum Direction {

        Up,
        Down,
        Left,
        Right,
        Forward,
        Back

    }

    public enum Sense { Clockwise = 0, CounterClockwise = 1 }

    public enum Extremum { Minimum = 0, Maximum = 1 }

    public enum Shape { None = 0, Circle = 1, Infinity = 2 }

    public enum ColliderType { Box = 0, Sphere = 1, Capsule = 2 }

    public enum Season {

        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3

    }

    public enum Day {

        Sunday = 0,
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6

    }

    public enum Month {

        January = 0,
        February = 1,
        March = 2,
        April = 3,
        May = 4,
        June = 5,
        July = 6,
        August = 7,
        September = 8,
        October = 9,
        November = 10,
        December = 11

    }

    public enum Colour {

        Yellow = 0,
        Orange = 1,
        Red = 2,
        Green = 3,
        Blue = 4,
        Purple = 5,
        Black = 6

    }

    public enum Ordinal { First = 0, Second = 1, Third = 2 }

    public enum Dimension { OneD = 0, TwoD = 1, ThreeD = 2 }

    public enum Side { Left = 0, Right = 1 }

    public enum State { Enabled = 0, Disabled = 1 }

}