using SkiaSharp;

namespace OnnxObjectDetection
{
    public class BoundingBoxDimensions
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Height { get; set; }
        public float Width { get; set; }
    }

    public class BoundingBox
    {
        public BoundingBoxDimensions Dimensions { get; set; }

        public string Label { get; set; }

        public float Confidence { get; set; }


        public SixLabors.ImageSharp.RectangleF Rect
        {
            get { return new SixLabors.ImageSharp.RectangleF(Dimensions.X, Dimensions.Y, Dimensions.Width, Dimensions.Height); }
        }

    public SKColor BoxColor { get; set; }

        public string Description => $"{Label} ({(Confidence * 100).ToString("0")}%)";


        private static readonly SKColor[] classColors = new SKColor[]
        {
            SKColors.Khaki, SKColors.Fuchsia, SKColors.Silver, SKColors.RoyalBlue,
            SKColors.Green, SKColors.Orange, SKColors.Purple, SKColors.Gold,
            SKColors.Red, SKColors.Aqua, SKColors.Lime, SKColors.AliceBlue,
            SKColors.Sienna, SKColors.Orchid, SKColors.Tan, SKColors.Pink,
            SKColors.Yellow, SKColors.HotPink, SKColors.Olive, SKColors.SandyBrown,
            SKColors.Teal
        };

        public static SKColor GetColor(int index) => index < classColors.Length ? classColors[index] : classColors[index % classColors.Length];
    }
}