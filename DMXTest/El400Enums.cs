using System;
using System.Collections.Generic;
using System.Text;

namespace DMXTest
{
    public class El400Enums
    {
        public enum Channel
        {
            Mode = 1,
            Pattern = 2,
            Reset = 9
        }

        public enum Mode
        {
            Off = 50, 
            Sound = 100,
            Auto = 170,
            DMX = 230
        }
        public enum Modifier
        {
            Strobe = 3,
            Dash = 4,
            PositionX = 5,
            PositionY = 6,
            Zoom = 7,
            Colour = 8,
            RotateX = 10,
            RotateY = 11,
            RotateZ = 12
        }

        public enum Colour
        {
            White = 1,
            Red = 20,
            Green = 40,
            Blue = 60,
            Yellow = 80,
            Purple = 100,
            MultiStaticYGBW = 120,
            MultiCycle = 140,
            SingleCycle = 200
        }

        public enum Direction
        {
            Clockwise,
            AntiClockwise
        }

        public enum Pattern
        {
            WallHorizontal = 1,
            WallVertical = 4,
            WallX = 6,
            Square = 8,
            WallDiagonalTopLeftBottomRight = 10,
            WallDiagonalTopRightBottomLeft = 12,
            SineWaveTight = 14,
            SquareSpiral = 16,
            Triangle = 18,
            WallScanVertical = 20,
            WallScanHorizontal = 22,
            Valley = 24,
            Circle = 26,
            Rectangle = 28,
            WallsOffsetVertical = 30,
            WallsOffsetHorizontal = 32,
            FortuneCookie = 34,
            Butterfly = 36,
            SineWaveWide = 38,
            WallXCorners = 40,
            Glitter = 42,
            Mountain = 44,
            WallSquareOpen = 46,
            CircleTunnelSmall = 48,
            CircleTunnelMedium = 50,
            CircleTunnelLarge = 52
        }

        public enum Preset
        {
            WallScanHorizontalSlow = 54,
            WallRotateAnticlockwise = 56,
            WallFiveSpotHorizontal = 58,
            WallScanVerticalSlow = 60,
            WallRotateClockwise = 62,
            WallFiveSpotVertical = 64,
            WallXRotateAnticlockwise = 66,
            WallX = 68,
            SquareSquashOffsetHorizontal = 70,
            SquareSquashVertical = 72,
            SquareSquashHorizontal = 74,
            Square = 76,
            SquareRotateAnticlockwise = 78,
            SquareFiveSpot = 80,
            WallSeesawHorizontal = 82,
            WallSeesawVertical = 84,
            WallRotate = 86,
            WallSeesawReverseHorizontal = 88,
            WallSeesawReverseVertical = 90,
            WallRotateLarge = 92,
            SineWaveSquashVertical = 94,
            SineWaveSquashHorizontal = 96,
            SquareSpiralRotate = 98,
            SquareSpiralFiveSpot = 100,
            TriangleSquashVertical = 102,
            TriangleFlashZoom = 104,
            TriangleRotateAnticlockwise = 106,
            WallsScanFlashVertical = 108,
            WallsShrinkVertical = 110,
            WallsAccordianVertical = 112,
            WallsRotateVertical = 114,
            WallsFiveSpot = 116,
            WallsDashedScan = 118,
            WallsAccordianHorizontal = 120,
            WallsHorizontalShrink = 122,
            WallsRotate = 124,
            WallsCorners = 126,
            ValleyRotate = 128,
            CirclePulse = 130,
            CircleSquashVertical = 132,
            CircleSquashHorizontal = 134,
            Circle = 136,
            CircleFiveSpot = 138,
            RectangleFlashZoom = 140,
            RectangleFlashGrow = 142,
            RectangleStretchGrow = 144,
            WallsOffsetSwapVertical = 146,
            // WallsRotate = 148,
            WallOffsetSwapHorizontal = 150,
            WallsRotateLarge = 152,
            FortuneCookieFlashZoom = 154,
            FortuneCookieRotate = 156,
            FortuneCookieJump = 158,
            PastyRotate = 160,
            TickSpotsZoom = 162,
            WallXStatic = 164,
            WallXSwapHorizontal = 166,
            WallXSwapVertical = 168,
            GlitterFlashZoom = 170,
            MountainValleySwap = 172,
            MountainTwist = 174,
            SquareFlashGrow = 176,
            CircleTwist = 178,
            ScribbleSmall = 180,
            CircleSmallFiveSpot = 182,
            ScribbleMedium = 184,
            CircleMediumFiveSpot = 186,
            ScribbleLarge = 188,
            ScribbleCorners = 190,
            ScribbleCrossSlow = 192,
            ScribbleCrossFast = 194,
            ScribbleCrossFaster = 196,
            ScribbleCrossFastest = 198,
            ScribbleGrowSlow = 200,
            ScribbleGrowFast = 202,
            ScribbleGrowFaster = 204,
            ScribbleGrowFastest = 206,
            ScribbleShrinkSlow = 208,
            ScribbleShrinkFast = 210,
            ScribbleShrinkFaster = 212,
            ScribbleShrinkFastest = 214,
            ScribbleGrowShrinkSlow = 216,
            ScribbleGrowShrinkFast = 218,
            ScribbleGrowShrinkFaster = 220,
            ScribbleGrowShrinkFastest = 222,
            SquareCrossSlow = 224,
            SquareCrossFast = 226,
            SquareCrossFaster = 228,
            SquareCrossFastest = 230,
            SquareGrow = 232,
            SquareShrink = 240,
            SquareGrowShrink = 248
        }

        public enum Strobe
        {
            TBCa = 1,
            TBCb = 2
        }

        public enum Dash
        {
            TBCa = 1,
            TBCb = 2
        }

        public enum Zoom
        {
            None = 1,
            ZoomSmallest = 34,
            ZoomSmall = 36,
            ZoomMedium = 42,
            ZoomLarge = 48,
            ZoomLarger = 54,
            ZoomLargest = 60,
            AutoZoomSlow = 93,
            AutoZoomFast = 106,
            AutoZoomFaster = 120,
            AutoZoomFastest = 134,
            JumpZoomSlow = 147,
            JumpAuto = 201
        }
    }
}
