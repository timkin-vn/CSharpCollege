using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FifteenGame.Wpf
{
    internal static class PuzzlePictures
    {
        public const int PictureCount = 5;
        private const int BoardSize = 4;
        private static readonly int[] ImageNumbers = { 1, 3, 4, 5, 7 };
        private static readonly ImageSource[][] Pictures = new ImageSource[PictureCount][];

        public static ImageSource Tile(int picture, int value)
        {
            if (value < 1 || value >= BoardSize * BoardSize) return null;
            var index = picture % PictureCount;
            if (Pictures[index] == null) Pictures[index] = Load(ImageNumbers[index]);
            return Pictures[index][value - 1];
        }

        private static ImageSource[] Load(int number)
        {
            var uri = new Uri($"pack://application:,,,/FifteenGame.Wpf;component/PuzzleImages/Image{number}.jpg");
            var picture = new BitmapImage(uri);
            var tiles = new ImageSource[BoardSize * BoardSize - 1];
            for (var index = 0; index < tiles.Length; index++)
            {
                var column = index % BoardSize;
                var row = index / BoardSize;
                var left = picture.PixelWidth * column / BoardSize;
                var top = picture.PixelHeight * row / BoardSize;
                var right = picture.PixelWidth * (column + 1) / BoardSize;
                var bottom = picture.PixelHeight * (row + 1) / BoardSize;
                var tile = new CroppedBitmap(picture, new Int32Rect(left, top, right - left, bottom - top));
                tile.Freeze();
                tiles[index] = tile;
            }
            return tiles;
        }
    }
}
