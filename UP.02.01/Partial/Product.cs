using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace UP._02._01
{
    public partial class Product 
    {
        public BitmapImage CoverPathImg
        {
            get
            {
                var fileName = string.IsNullOrWhiteSpace(CoverPath) ? "picture.png" : CoverPath;
                var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
                if (!File.Exists(imgPath))
                    return null;

                BitmapImage bitmap = new BitmapImage();
                //using (var stream = new FileStream(imgPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                //{
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imgPath);
                    bitmap.EndInit();
                    
                //}
                bitmap.Freeze();

                return bitmap;
            }
            //set
            //{
            //    _coverPathImg = value;
            //}
        }

        public bool IsDiscountBig => Count > 0 && Discount > 15;
        public bool IsOld => ID != 0;
        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
            }
        }
        public bool IsProd => Count > 0;
        private decimal _totalPrice = Prise;

        public decimal totalPrice {
            get
            {
                if (IsDiscount)
                {
                    _totalPrice = Prise - (Prise * Discount / 100);
                }
                return _totalPrice;
            }
            set
            {
                _totalPrice = value ;
            }
        }

        public string CategoryNameAndName => $"{ProductsCategory?.Name}  |  {Name}";
        public bool IsDiscount => IsProd && Discount > 0;
    }
}
