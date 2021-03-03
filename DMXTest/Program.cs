using System;
using static DMXTest.El400Enums;

namespace DMXTest
{
    class Program
    {
        const int MAX_CHANNEL_COUNT = 12;

        static void Main(string[] args)
        {
            Console.WriteLine("Please enter (T)est Mode or (R)un sequence:");

            while (true)
            {
                var input = Console.ReadLine().Trim().ToLower();

                switch (input)
                {
                    case "t":
                        TestMode();
                        break;

                    case "r":
                        RunSequence();
                        break;

                    default:
                        break;
                }
                break;
            }
        }

        private static void TestMode()
        {
            Console.WriteLine("Started Test Mode.  Use format (channel, value). Type \"exit\" to quit");
            Controller.StartDevice();
            Controller.SetChannelCount(MAX_CHANNEL_COUNT);
            Controller.SetData((int)Channel.Mode, (int)Mode.DMX);
            while (true)
            {
                var input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    continue;
                }

                if (input?.Trim() == "exit")
                {
                    break;
                }

                var ar = input?.Trim().Split(",");
    
                Controller.SetData(Convert.ToInt32(ar[0]), Convert.ToInt32(ar[1]));
            }
            Controller.StopDevice();

        }
        private static void RunSequence()
        {
            Console.WriteLine("Running Sequence...\r\n");
            using var ctr = new Controller(MAX_CHANNEL_COUNT, Mode.Off);
            ctr.SequenceEvent += delegate (object sender, SequenceInfo sequenceInfo) { WriteConsoleOutput(sequenceInfo); };
            ctr.RotationEvent += delegate (object sender, RotationInfo rotationInfo) { WriteConsoleOutput(rotationInfo); };
            ctr.ZoomEvent += delegate (object sender, Zoom zoom) { WriteConsoleOutput(zoom); };
            ctr.ColourEvent += delegate (object sender, Colour colour) { WriteConsoleOutput(colour); };

            // Sequence Start:
            // ...
            ctr.SetPattern(Pattern.Square, Colour.MultiStaticYGBW);
            ctr.SetZoom(Zoom.AutoZoomFast); 
            ctr.Rotate(Direction.Clockwise, 720, 10000);

        }

        private static void WriteConsoleOutput(SequenceInfo sequenceInfo)
        {
            ConsoleColor originalColour = Console.ForegroundColor;
            Console.ForegroundColor = ColourToConsoleColor(sequenceInfo.Colour);
            Console.WriteLine($"{sequenceInfo.Pattern} {sequenceInfo.Colour} ");
            if (sequenceInfo.TimeMs > 0) {
                Console.Write($" for { sequenceInfo.TimeMs} ms");
            }
             Console.ForegroundColor = originalColour;
        }

        private static void WriteConsoleOutput(RotationInfo rotationInfo) => Console.Write($"\rRotation {rotationInfo.Direction} Count {rotationInfo.RotationCount} Angle {rotationInfo.Angle}   ");
        private static void WriteConsoleOutput(Zoom zoom) => Console.WriteLine($"Zoom {zoom}");
        private static void WriteConsoleOutput(Colour colour) => Console.WriteLine($"Colour {colour}");

        private static ConsoleColor ColourToConsoleColor(Colour colour)
        {
            switch(colour)
            {
                case Colour.Red:
                    return ConsoleColor.Red;

                case Colour.Blue:
                    return ConsoleColor.Blue;

                case Colour.Green:
                    return ConsoleColor.Green;

                case Colour.Yellow:
                    return ConsoleColor.Yellow;

                case Colour.Purple:
                    return ConsoleColor.Magenta;

                default:
                    return ConsoleColor.White;
            }
        }

    }
}
