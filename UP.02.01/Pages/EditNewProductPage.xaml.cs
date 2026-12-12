using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace UP._02._01.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditNewProductPage.xaml
    /// </summary>
    public partial class EditNewProductPage : Page, INotifyPropertyChanged
    {
        private Product _product;
        public Product Product
        {
            get { return _product; }
            set
            {
                _product = value;
                OnPropertyChanged(nameof(Product));
            }
        }

        private Product origProduct;

        public ObservableCollection<ProductsCategory> productsCategories { get; } = new ObservableCollection<ProductsCategory>();
        public List<Supplier> Suppliers { get; set; }
        public List<Manufacturer> Manufactureres { get; set; }
        private bool isNew = true;
        private string pathDirectory;

        private BitmapImage _coverPaht;
        public BitmapImage CoverPath
        {
            get => _coverPaht;
            set
            {
                _coverPaht = value;
                OnPropertyChanged(nameof(CoverPath));
            }
        }
        public EditNewProductPage(Product product = null)
        {
            isNew = product == null;
            if (product == null) product = new Product();
            origProduct = Clone(product);
            this.Product = product ?? new Product();


            Suppliers = Core.context.Suppliers.ToList();
            Manufactureres = Core.context.Manufacturers.ToList();

            InitializeComponent();
            DataContext = this;

            btnDelete.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;

            pathDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;
            pathDirectory = $"{pathDirectory}\\images";
            CoverPath = Product.CoverPathImg;

            var categories = Core.context.ProductsCategories;

            productsCategories.Clear();
            foreach (ProductsCategory category in categories)
            {
                productsCategories.Add(category);
            }

        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text[0]);
        }
        private void NavigateBack()
        {
            NavigationService.GoBack();
        }


        /// <summary>
        /// Метод сохраняет изображение в папке проекта.
        /// </summary>
        private void SaveImg()
        {
            //var filePath = Product.CoverPath;
            string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            Directory.CreateDirectory(targetDir);



            string destPath = Path.Combine(targetDir, Product.CoverPath);




            if (!isNew && !string.Equals(origProduct.CoverPath, "picture.png") )
            {
                string oldImgPath = Path.Combine(targetDir, origProduct.CoverPath);
                if (File.Exists(oldImgPath) && !File.Equals(destPath, oldImgPath))
                {
                    File.Delete(oldImgPath);
                }

            }

            //var encoder = new JpegBitmapEncoder();
            //encoder.Frames.Add(BitmapFrame.Create(CoverPath));

            //using (var stream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
            //{
            //    encoder.Save(stream);
            //}

            File.Copy(CoverPath.UriSource.LocalPath, destPath, true);
            //File.Copy(CoverPath, $"{pathDirectory}\\{Product.CoverPath}");
        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine(Product.CoverPathImg);
            var res = new OpenFileDialog();
            res.Filter = "(*.jpg;*.png)|*.jpg;*.png";


            if (res.ShowDialog() == true)
            {
                //if (res.)
                var filePath = res.FileName;
                //var fileInfo = new FileInfo(filePath);
                var bitmap = new BitmapImage();
                //using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                //{
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource= new Uri(filePath);
                    bitmap.EndInit();
                //}
                bitmap.Freeze();
                CoverPath = bitmap;

                Product.CoverPath = Path.GetFileName(filePath);
                OnPropertyChanged(nameof(Product));
            }

        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBoxHelper.MessQuestion("Вы действительно хотите удалить продукт?");
            if (result)
            {
                if(Core.context.ProductsOrders.Any(d=>d.ProductId == Product.ID))
                {
                    MessageBoxHelper.MessError("Продукт не удален");
                    return;
                }
                //Product.IsActive = false;
                try
                {
                    Core.context.Products.Remove(Product);
                    Core.context.SaveChanges();
                }
                catch (Exception)
                {
                    MessageBoxHelper.MessError("ER:Продукт не удален");

                    return;
                }
                MessageBoxHelper.MessInformation("Продукт успешно удален");
                NavigateBack();

            }

        }

        private bool CheckField()
        {
            if (string.IsNullOrWhiteSpace(Product.Name) ||
                string.IsNullOrWhiteSpace(Product.Deskription) ||
                string.IsNullOrWhiteSpace(Product.UnitOfMeasures) ||
                Product.ProductsCategory == null ||
                Product.Supplier == null ||
                Product.Manufacturer == null ||
                Product.Prise == 0)
                return false;
            return true;
        }

        private void BtnSaveOrCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckField())
            {
                MessageBoxHelper.MessWarning("Есть незаполненные поля");
                return;
            }
            try
            {
                if (isNew)
                    Core.context.Products.Add(Product);
                Core.context.SaveChanges();
                if (Product.CoverPath != origProduct.CoverPath)
                    SaveImg();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.MessError($"Error: {ex}");
                return;
            }
            MessageBoxHelper.MessInformation(!isNew ? "Все изменения успешно сохранены" : "Продукт успешно создан");
            NavigateBack();

        }

        private void Window_Error(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
            {
                txtPrice.Text = Product.Prise.ToString().Replace(',', '.');
                MessageBoxHelper.MessError("Неверный формат");
            }
        }
        public Product Clone(Product product)
        {
            var origProd = new Product
            {
                Name = product.Name,
                Deskription = product.Deskription,
                UnitOfMeasures = product.UnitOfMeasures,
                Prise = product.Prise,
                SupplierId = product.SupplierId,
                ManufacturerId = product.ManufacturerId,
                ProductCategoryId = product.ProductCategoryId,
                Discount = product.Discount,
                Count = product.Count,
                CoverPath = product.CoverPath
            };
            return origProd;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //if (MessageBoxHelper.MessQuestion("Есть несохраненные изменения.\n\nВы действительно хотите выйти?"))
            
                Product.CoverPath = origProduct.CoverPath;
                Product.Name = origProduct.Name;
                Product.UnitOfMeasures = origProduct.UnitOfMeasures;
                Product.Prise = origProduct.Prise;
                Product.SupplierId = origProduct.SupplierId;
                Product.ManufacturerId = origProduct.ManufacturerId;
                Product.ProductCategoryId = origProduct.ProductCategoryId;
                Product.Discount = origProduct.Discount;
                Product.Count = origProduct.Count;
                Product.Deskription = origProduct.Deskription;
                Product.CoverPath = origProduct.CoverPath;
                NavigateBack();
            return;
            //}

            //this.Close();
        }
    }
}
