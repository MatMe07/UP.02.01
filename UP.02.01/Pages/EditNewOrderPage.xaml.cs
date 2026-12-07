using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP._02._01.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditNewOrderPage.xaml
    /// </summary>
    public partial class EditNewOrderPage : Page, INotifyPropertyChanged
    {

        private Order _OldOrder = new Order();
        private Order _order;
        public Order Order
        {
            get => _order;
            set
            {
                _order = value;
                OnPropertyChanged(nameof(Order));
            }
        }
        private bool isNew = false;
        public List<OrderStatus> orderStatuses { get; set; }
        public List<PickupPoint> PickupPoints { get; set; }
        public EditNewOrderPage(Order order = null)
        {
            isNew = order == null;
            order = order ?? new Order() { DateOrder = DateTime.Now, DateDelivery = DateTime.Now.AddDays(2) };
            Order = order;

            _OldOrder.ID = order.ID;
            _OldOrder.Articule = order.Articule;
            _OldOrder.PickupPoint = order.PickupPoint;
            _OldOrder.CodeOptaining = order.CodeOptaining;
            _OldOrder.OrderStatus = order.OrderStatus;

            orderStatuses = Core.context.OrderStatuses.ToList();

            PickupPoints = Core.context.PickupPoints.ToList();

            InitializeComponent();
            DataContext = this;
            btnDelete.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
        }


        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void NavigateBack()
        {
            NavigationService.GoBack();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Order.Equals(_OldOrder))
            {
                //this.Close();
                NavigateBack();
                return;
            }
            if (MessageBoxHelper.MessQuestion("Есть несохраненные изменения.\n\nВы действительно хотите выйти?"))
            {
                Order.ID = _OldOrder.ID;
                Order.Articule = _OldOrder.Articule;
                Order.PickupPoint = _OldOrder.PickupPoint;
                Order.CodeOptaining = _OldOrder.CodeOptaining;
                Order.OrderStatus = _OldOrder.OrderStatus;
                NavigateBack();
            }
        }

        /// <summary>
        /// Проверяет заполнены ли основные поля
        /// </summary>
        /// <returns>
        /// true, если все поля заполнены;
        /// иначе - false
        /// </returns>
        private bool CheckField()
        {
            if (string.IsNullOrWhiteSpace(Order.Articule) ||
                Order.PickupPoint == null ||
                Order.OrderStatus == null)
                return false;
            return true;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBoxHelper.MessQuestion("Вы дейстительно хотите удалить заказ?");
                if (result)
                {
                    var prodOrders = Core.context.ProductsOrders.Where(po=>po.OrderId == Order.ID).ToList();
                    foreach (var ProdOrder in prodOrders)
                    {
                        Core.context.ProductsOrders.Remove(ProdOrder);
                        Core.context.SaveChanges();
                    }
                    
                    Core.context.Orders.Remove(Order);
                    Core.context.SaveChanges();

                    MessageBoxHelper.MessInformation("Заказ успешно удален");
                    NavigateBack();
                }
            }
            catch (Exception ex)
            {
                MessageBoxHelper.MessError($"Error: {ex}");
                return;
            }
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
                {
                    Order.ClientId = UserData.User.ID;
                    Order.CodeOptaining = Core.context.Orders.OrderByDescending(o => o.CodeOptaining).FirstOrDefault().CodeOptaining + 1;
                }
                Core.context.Orders.AddOrUpdate(Order);
                Core.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.MessError($"Error: {ex}");
                return;
            }

            MessageBoxHelper.MessInformation(!isNew ? "Все изменения успешно сохранены" : "Заказ успешно создан");
            NavigateBack();

        }
    }
}
