
using Microsoft.ML.Transforms.Image;
using System.Drawing;

namespace OnnxObjectDetection
{
    public struct ImageSettings
    {
        public const int imageHeight = 416;
        public const int imageWidth = 416;
    }

    public class ImageInputData
    {
        public string ImagePath { get; set; }
    }
}
