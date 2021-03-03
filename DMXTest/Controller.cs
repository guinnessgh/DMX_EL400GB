using System;
using System.Runtime.InteropServices;
using System.Threading;
using static DMXTest.El400Enums;

namespace DMXTest
{
    public struct SequenceInfo
    {
        public Pattern Pattern { get; internal set; }
        public Colour Colour { get; internal set; }
        public int TimeMs { get; internal set; }
    }

    public struct RotationInfo
    {
        public Direction Direction { get; internal set; }
        public int RotationCount { get; internal set; }
        public int Angle { get; internal set; }
    }

    public class Controller : IDisposable
    {
        [DllImport(@"K8062D.dll")]
        public extern static void StartDevice();

        [DllImport(@"K8062D.dll")]
        public extern static void SetChannelCount(int Count);

        [DllImport(@"K8062D.dll")]
        public extern static void SetData(int Channel, int Data);

        [DllImport(@"K8062D.dll")]
        public extern static void StopDevice();

        public event EventHandler<SequenceInfo> SequenceEvent;
        public event EventHandler<RotationInfo> RotationEvent;
        public event EventHandler<Zoom> ZoomEvent;
        public event EventHandler<Colour> ColourEvent;

        public Mode Mode { get; set; }
        private int _currentRotation = 0;

        public Controller(int maxChannelCount, Mode startupMode)
        {
            StartDevice();
            SetChannelCount(maxChannelCount);

            Mode = startupMode;
            SetMode(startupMode);
        }

        public void SetMode(Mode mode)
        {
            SetData((int)Channel.Mode, (int)mode);
        }

        public void SetPattern(Pattern pattern, Colour colour)
        {
            SetPattern(pattern, colour, 0);
        }

        public void SetPattern(Pattern pattern, Colour colour, int waitTimeMs)
        {
            if (Mode != Mode.DMX) SetMode(Mode.DMX);

            SetData((int)Modifier.Colour, (int)colour);
            SetData((int)Channel.Pattern, (int)pattern);

            SequenceEvent?.Invoke(this,
                new SequenceInfo()
                {
                    Pattern = pattern,
                    Colour = colour,
                    TimeMs = waitTimeMs
                });

            if (waitTimeMs > 0)
            {
                Thread.Sleep(waitTimeMs);
            }
        }

        public void SetPreset(Preset preset, Colour? colour)
        {
            if (colour != null)
            {
                SetData((int)Channel.Mode, (int)Mode.Off);
                SetData((int)Channel.Pattern, (int)Pattern.WallHorizontal);
                SetData((int)Modifier.Colour, (int)colour.Value);
            }
            SetData((int)Channel.Pattern, (int)preset);
        }

        public void SetColour(Colour colour)
        {
            SetData((int)Modifier.Colour, (int)colour);
            ColourEvent?.Invoke(this, colour);
        }

        public void SetZoom(Zoom zoom)
        {
            SetData((int)Modifier.Zoom, (int)zoom);
            ZoomEvent?.Invoke(this, zoom);
        }

        public void SetModifier(Modifier modifier, int value)
        {
            SetData((int) modifier, value);
        }


        public void Rotate(Direction direction, int degrees, int totalTimeMs)
        {
            const int fullRotation = 180;
            const int minimumPauseMs = 25;
            
            int dmxRotateStep = (direction == Direction.AntiClockwise) ? 5 : -5;
            double dmxDegrees = (degrees / 2);

            int stepsRequired = (int)Math.Ceiling(dmxDegrees / Math.Abs(dmxRotateStep));

            for(int i = 0; i <= stepsRequired; i++)
            {
                _currentRotation += dmxRotateStep;

                if(_currentRotation >= fullRotation)
                {
                    _currentRotation = 0 + (_currentRotation - fullRotation);
                } else if (_currentRotation <= 0)
                {
                    _currentRotation = fullRotation;
                }

                SetData((int)Modifier.RotateZ, _currentRotation);
                RotationEvent?.Invoke(this, new RotationInfo()
                {
                    Direction = direction,
                    RotationCount = (i * Math.Abs(dmxRotateStep)) / fullRotation,
                    Angle = _currentRotation * 2  // Transpose to 360 degrees
                });

                var pause = Math.Max(totalTimeMs / stepsRequired, minimumPauseMs);
                Thread.Sleep(pause);
            }
        }

        public void RotateContinuously(Direction direction, int rotationCount, int totalTimeMs)
        {
            int rotationDegrees = rotationCount * 360;
            Rotate(direction, rotationDegrees, totalTimeMs);
        }

        public void RotateToZero(Direction direction, int totalTimeMs)
        {
            const int fullRotation = 180;
            int rotationDegrees = 0;

            if (direction == Direction.Clockwise)
            {
                rotationDegrees = (fullRotation - _currentRotation) * 2;
            }
            else if (direction == Direction.AntiClockwise) 
            {
                rotationDegrees = _currentRotation * 2;
            }
            Rotate(direction, rotationDegrees, totalTimeMs);
        }

        /// <summary>
        /// Resets modifier channels (3 - 12) to their default values (excluding Colour)
        /// </summary>
        public void ResetModifiers()
        {
            for (int i = 3; i <= 12; i++)
            {
                if (i == (int)Channel.Reset
                    || i == (int)Modifier.Colour)
                {
                    continue;   // Skip "reset" and "colour" channels
                }
                SetData(i, 1);
            }
        }

        public void Dispose()
        {
            StopDevice();
        }
    }
}
