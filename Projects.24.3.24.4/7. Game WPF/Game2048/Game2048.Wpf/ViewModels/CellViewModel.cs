using System.Windows;
using System.Windows.Media;

namespace Game2048.Wpf.ViewModels
{

    public class CellViewModel : ViewModelBase
    {
        private int _value;
        private string _theme = "Классика";
        private double _cornerRadius = 5;

        public int Value
        {
            get { return _value; }
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Text));
                    OnPropertyChanged(nameof(Background));
                    OnPropertyChanged(nameof(Foreground));
                    OnPropertyChanged(nameof(FontSize));
                }
            }
        }

        public string Theme
        {
            get { return _theme; }
            set
            {
                if (_theme != value)
                {
                    _theme = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Background));
                    OnPropertyChanged(nameof(Foreground));
                }
            }
        }

        public double CornerRadiusValue
        {
            get { return _cornerRadius; }
            set
            {
                if (_cornerRadius != value)
                {
                    _cornerRadius = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TileCornerRadius));
                }
            }
        }

        public CornerRadius TileCornerRadius
        {
            get { return new CornerRadius(_cornerRadius); }
        }

        public string Text
        {
            get { return _value == 0 ? string.Empty : _value.ToString(); }
        }

        public double FontSize
        {
            get
            {
                if (_value >= 1024) return 22;
                if (_value >= 128) return 26;
                return 30;
            }
        }

        public Brush Background
        {
            get { return new SolidColorBrush(GetColor(_value, _theme)); }
        }

        public Brush Foreground
        {
            get
            {
                if (_theme == "Тёмная" || _theme == "Неон")
                    return Brushes.White;
                if (_theme == "Пастель")
                    return new SolidColorBrush(Color.FromRgb(0x4A, 0x44, 0x53));
                if (_theme == "Океан")
                    return _value <= 4 ? new SolidColorBrush(Color.FromRgb(0x00, 0x4D, 0x40)) : Brushes.White;
                return _value <= 4 ? Brushes.DimGray : Brushes.White;
            }
        }

        private static Color GetColor(int value, string theme)
        {
            if (theme == "Тёмная")
            {
                switch (value)
                {
                    case 0: return Color.FromRgb(0x31, 0x32, 0x44);
                    case 2: return Color.FromRgb(0x45, 0x47, 0x5A);
                    case 4: return Color.FromRgb(0x58, 0x5B, 0x70);
                    case 8: return Color.FromRgb(0x3B, 0x59, 0x98);
                    case 16: return Color.FromRgb(0x4A, 0x69, 0xBD);
                    case 32: return Color.FromRgb(0x6A, 0x1B, 0x9A);
                    case 64: return Color.FromRgb(0x8E, 0x24, 0xAA);
                    case 128: return Color.FromRgb(0xD8, 0x1B, 0x60);
                    case 256: return Color.FromRgb(0xE5, 0x39, 0x35);
                    case 512: return Color.FromRgb(0xFB, 0x8C, 0x00);
                    case 1024: return Color.FromRgb(0xF4, 0x51, 0x1E);
                    case 2048: return Color.FromRgb(0x00, 0xC8, 0x53);
                    default: return Color.FromRgb(0x00, 0xE6, 0x76);
                }
            }

            if (theme == "Неон")
            {
                switch (value)
                {
                    case 0: return Color.FromRgb(0x1A, 0x1D, 0x3A);
                    case 2: return Color.FromRgb(0x28, 0x2C, 0x5A);
                    case 4: return Color.FromRgb(0x36, 0x3B, 0x7A);
                    case 8: return Color.FromRgb(0x00, 0x83, 0x8F);
                    case 16: return Color.FromRgb(0x00, 0xAC, 0xC1);
                    case 32: return Color.FromRgb(0x5E, 0x35, 0xB1);
                    case 64: return Color.FromRgb(0x8E, 0x24, 0xAA);
                    case 128: return Color.FromRgb(0xD5, 0x00, 0xF9);
                    case 256: return Color.FromRgb(0xF5, 0x00, 0x57);
                    case 512: return Color.FromRgb(0xFF, 0x17, 0x44);
                    case 1024: return Color.FromRgb(0xFF, 0x91, 0x00);
                    case 2048: return Color.FromRgb(0x00, 0xE6, 0x76);
                    default: return Color.FromRgb(0x00, 0xE5, 0xFF);
                }
            }

            if (theme == "Пастель")
            {
                switch (value)
                {
                    case 0: return Color.FromRgb(0xEB, 0xE3, 0xEB);
                    case 2: return Color.FromRgb(0xFD, 0xED, 0xEC);
                    case 4: return Color.FromRgb(0xFA, 0xDB, 0xD8);
                    case 8: return Color.FromRgb(0xF9, 0xE7, 0x9F);
                    case 16: return Color.FromRgb(0xFA, 0xD7, 0xA0);
                    case 32: return Color.FromRgb(0xF5, 0xB7, 0xB1);
                    case 64: return Color.FromRgb(0xD7, 0xBD, 0xE2);
                    case 128: return Color.FromRgb(0xAE, 0xD6, 0xF1);
                    case 256: return Color.FromRgb(0xA3, 0xE4, 0xD7);
                    case 512: return Color.FromRgb(0xA9, 0xDF, 0xBF);
                    case 1024: return Color.FromRgb(0xF7, 0xDC, 0x6F);
                    case 2048: return Color.FromRgb(0xF1, 0x94, 0x8A);
                    default: return Color.FromRgb(0xC3, 0x9B, 0xD3);
                }
            }

            if (theme == "Океан")
            {
                switch (value)
                {
                    case 0: return Color.FromRgb(0xB2, 0xEB, 0xF2);
                    case 2: return Color.FromRgb(0xE0, 0xF7, 0xFA);
                    case 4: return Color.FromRgb(0x80, 0xDE, 0xEA);
                    case 8: return Color.FromRgb(0x4D, 0xD0, 0xE1);
                    case 16: return Color.FromRgb(0x26, 0xC6, 0xDA);
                    case 32: return Color.FromRgb(0x00, 0xAC, 0xC1);
                    case 64: return Color.FromRgb(0x00, 0x97, 0xA7);
                    case 128: return Color.FromRgb(0x00, 0x83, 0x8F);
                    case 256: return Color.FromRgb(0x00, 0x60, 0x64);
                    case 512: return Color.FromRgb(0x02, 0x77, 0xBD);
                    case 1024: return Color.FromRgb(0x01, 0x57, 0x9B);
                    case 2048: return Color.FromRgb(0x00, 0xC8, 0x53);
                    default: return Color.FromRgb(0x1A, 0x23, 0x7E);
                }
            }

            switch (value)
            {
                case 0: return Color.FromRgb(0xCD, 0xC1, 0xB4);
                case 2: return Color.FromRgb(0xEE, 0xE4, 0xDA);
                case 4: return Color.FromRgb(0xED, 0xE0, 0xC8);
                case 8: return Color.FromRgb(0xF2, 0xB1, 0x79);
                case 16: return Color.FromRgb(0xF5, 0x95, 0x63);
                case 32: return Color.FromRgb(0xF6, 0x7C, 0x5F);
                case 64: return Color.FromRgb(0xF6, 0x5E, 0x3B);
                case 128: return Color.FromRgb(0xED, 0xCF, 0x72);
                case 256: return Color.FromRgb(0xED, 0xCC, 0x61);
                case 512: return Color.FromRgb(0xED, 0xC8, 0x50);
                case 1024: return Color.FromRgb(0xED, 0xC5, 0x3F);
                case 2048: return Color.FromRgb(0xED, 0xC2, 0x2E);
                default: return Color.FromRgb(0x3C, 0x3A, 0x32);
            }
        }
    }
}
