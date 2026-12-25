using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Exceptions;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Wpf.ViewModels
{
    public class ClientShellViewModel : ViewModelBase
    {
        private readonly IShopService _shop;
        private readonly IAccountService _accounts;
        private readonly IFileStorageService _files;
        private readonly IDialogService _dialogs;
        private readonly ContentManager _content;
        private readonly IServiceProvider _provider;

        private object? _page;
        private bool _isBusy;

        public ClientShellViewModel(IShopService shop, IAccountService accounts, IFileStorageService files,
            IDialogService dialogs, NotificationService notifications, ContentManager content, IServiceProvider provider)
        {
            _shop = shop;
            _accounts = accounts;
            _files = files;
            _dialogs = dialogs;
            _content = content;
            _provider = provider;
            Notifications = notifications;
        }

        public NotificationService Notifications { get; }

        public object? Page
        {
            get => _page;
            private set => SetProperty(ref _page, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    OnPropertyChanged(nameof(IsReady));
                }
            }
        }

        public bool IsReady => !IsBusy;

        public RelayCommand ShowHome => new(Start);

        public RelayCommand ShowCatalog => new(() => OpenCatalog(new CatalogPage()));

        public RelayCommand ShowCategories => new(() => Run(_shop.GetCategories, c => Page = new CategoriesPage(c)));

        public RelayCommand ShowCart => new(OpenCart);

        public RelayCommand ShowOrders => new(() => Run(_shop.GetOrders, o => Page = new OrdersPage(o)));

        public RelayCommand ShowProfile => new(() => Run(_accounts.GetProfile, p => Page = new ProfilePage(p)));

        public RelayCommand Logout => new(() =>
        {
            _accounts.SignOut();
            Page = null;
            _content.SetContent(_provider.GetRequiredService<StartPage>());
        });

        public ParamCommand<CatalogPage> Search => new(OpenCatalog);

        public ParamCommand<ProductCategory> OpenCategory => new(c => OpenCatalog(new CatalogPage { Category = c }));

        public ParamCommand<Product> OpenProduct => new(product => Run(
            () => _shop.GetProduct(product.Id) ?? throw new ServiceValidationException("Товар больше недоступен."),
            p => Page = new ProductPage
            {
                Product = p,
                Images = p.Images.Select(i => _files.GetFullPath(i.Path)).ToList(),
            }));

        public ParamCommand<ProductPage> AddToCart => new(page =>
        {
            if (!int.TryParse(page.Quantity, out var count))
            {
                Notifications.Error("Введите количество целым числом.");
                return;
            }

            Run(() => _shop.AddToCart(page.Product.Id, count), priceChanged => Notifications.Success(
                priceChanged ? "Добавлено. Цена позиции обновлена до актуальной." : "Товар добавлен в корзину."));
        });

        public ParamCommand<CartItem> Increase => new(i => ChangeCart(() => _shop.SetCartCount(i.ProductId, i.Count + 1)));

        public ParamCommand<CartItem> Decrease => new(i =>
        {
            if (i.Count > 1)
            {
                ChangeCart(() => _shop.SetCartCount(i.ProductId, i.Count - 1));
            }
        });

        public ParamCommand<CartItem> Remove => new(i => ChangeCart(() => _shop.RemoveFromCart(i.ProductId)));

        public RelayCommand Checkout => new(() => Run(
            () => (Items: _shop.GetCart(), Profile: _accounts.GetProfile()),
            data =>
            {
                var changed = data.Items.Where(i => i.PriceChanged && i.IsAvailable).ToList();
                if (changed.Count > 0)
                {
                    var list = string.Join("\n", changed.Select(i => $"{i.ProductName}: {i.Price:N2} → {i.CurrentPrice:N2} ₽"));
                    if (_dialogs.Confirm($"Цены изменились:\n{list}\n\nПринять новую стоимость?"))
                    {
                        Run(() => { _shop.AcceptCurrentPrices(); return true; }, _ => Checkout.Execute(null));
                    }

                    return;
                }

                var problem = data.Items.FirstOrDefault(i => i.Warning.Length > 0);
                if (problem != null)
                {
                    Notifications.Error($"{problem.ProductName}: {problem.Warning}");
                    return;
                }

                Page = new CheckoutPage { Items = data.Items, Address = data.Profile.Address };
            }));

        public ParamCommand<CheckoutPage> ConfirmOrder => new(page =>
        {
            if (!_dialogs.Confirm($"Оформить заказ на {page.Total:N2} ₽?\nАдрес: {page.Address}"))
            {
                return;
            }

            Run(() => _shop.GetOrder(_shop.PlaceOrder(page.Address, page.Total)), order =>
            {
                Page = new OrderPage(order);
                Notifications.Success($"Заказ №{order.Id} оформлен.");
            });
        });

        public ParamCommand<Order> OpenOrder => new(o => Run(() => _shop.GetOrder(o.Id), order => Page = new OrderPage(order)));

        public ParamCommand<ProfilePage> SaveProfile => new(page => Run(
            () => { _accounts.UpdateProfile(page.Profile); return true; },
            _ => Notifications.Success("Данные сохранены.")));

        public void ChangePassword(string oldPassword, string newPassword, Action onSuccess) => Run(
            () => { _accounts.ChangePassword(oldPassword, newPassword); return true; },
            _ =>
            {
                onSuccess();
                Notifications.Success("Пароль изменён.");
            });

        public void Start() => Run(
            () => (Profile: _accounts.GetProfile(),
                   Products: _shop.GetProducts(null, null, ProductSortField.CreatedAt, true).Take(4).ToList()),
            d => Page = new HomePage($"Здравствуйте, {d.Profile.FirstName}!", ToCards(d.Products)));

        private List<ProductCard> ToCards(IEnumerable<Product> products) => products
            .Select(p => new ProductCard(p, p.Images.Select(i => _files.GetFullPath(i.Path)).FirstOrDefault()))
            .ToList();

        private void OpenCart() => Run(_shop.GetCart, items => Page = new CartPage(items));

        private void ChangeCart(Action action) => Run(
            () => { action(); return _shop.GetCart(); },
            items => Page = new CartPage(items));

        private void OpenCatalog(CatalogPage request)
        {
            var sort = request.Sort ?? request.SortOptions[0];
            var categoryId = request.Category?.Id > 0 ? request.Category.Id : (int?)null;
            Run(
                () => (Categories: _shop.GetCategories(),
                       Products: _shop.GetProducts(request.Search, categoryId, sort.Field, sort.Descending)),
                d =>
                {
                    var categories = new List<ProductCategory> { new() { Name = "Все категории" } };
                    categories.AddRange(d.Categories);
                    var page = new CatalogPage { Search = request.Search, Categories = categories, Products = ToCards(d.Products) };
                    page.Sort = page.SortOptions.First(s => s.Title == sort.Title);
                    page.Category = categories.FirstOrDefault(c => c.Id == (categoryId ?? 0));
                    Page = page;
                });
        }

        /// <summary>Выполняет запрос в фоне: индикатор загрузки и единая обработка ошибок.</summary>
        private async void Run<T>(Func<T> work, Action<T> done)
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            try
            {
                var result = await Task.Run(work);
                IsBusy = false;
                done(result);
            }
            catch (Exception e) when (e is ServiceValidationException or UnauthorizedAccessException)
            {
                IsBusy = false;
                Notifications.Error(e.Message);
            }
            catch (Exception)
            {
                IsBusy = false;
                Notifications.Error("Не удалось выполнить операцию. Проверьте подключение к базе данных.");
            }
        }
    }
}
