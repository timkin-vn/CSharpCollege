using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.ViewServices;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace Marketplace.Wpf.ViewModels;

public class ShopViewModel : ViewModelBase
{
    readonly IProductService products;
    readonly IOrderService orders;
    readonly Client? client;
    List<Product> catalog = [];
    readonly Dictionary<int,int> basket = new();

    public bool Admin => client == null;
    public bool Customer => !Admin;
    public string UserName => client == null ? "Администратор · демо" : $"{client.FirstName} {client.LastName}";
    public string OrdersTitle => Admin ? "Все заказы" : "Мои заказы";
    public string CatalogTitle => Admin ? "Управление товарами" : "Каталог";
    public string CartTitle => $"Корзина  ·  {basket.Values.Sum()}";
    public string Total => $"Итого   {Cart.Sum(x=>x.Price*x.Count):N2} ₽";
    public string Notice { get; private set; } = "";
    public string EditorTitle => selectedId==0 ? "Новый товар" : $"Товар №{selectedId}";
    public List<ProductCategory> Categories { get; }
    public List<ProductCategory> Filters { get; }
    public ObservableCollection<OrderProductDto> Cart { get; } = [];
    public List<OrderView> History { get; private set; } = [];
    OrderView? selectedOrder;
    public OrderView? SelectedOrder
    {
        get => selectedOrder;
        set { selectedOrder=value; OnPropertyChanged(nameof(SelectedOrder)); }
    }
    public ProductCategory? EditCategory { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Price { get; set; } = "";
    public string Stock { get; set; } = "";
    int selectedId, stockVersion;
    string search = "";
    int filterId;
    public string Search
    {
        get => search;
        set { search=value ?? ""; OnPropertyChanged(nameof(Items)); }
    }
    public int FilterId
    {
        get => filterId;
        set { filterId=value; OnPropertyChanged(nameof(Items)); }
    }
    public IEnumerable<Product> Items => catalog.Where(x=>(FilterId==0 || x.Category.Id==FilterId)
        && x.Name.Contains(search.Trim(),StringComparison.CurrentCultureIgnoreCase));

    public RelayCommand Add { get; }
    public RelayCommand Less { get; }
    public RelayCommand Remove { get; }
    public RelayCommand Buy { get; }
    public RelayCommand Save { get; }
    public RelayCommand Edit { get; }
    public RelayCommand NewProduct { get; }
    public RelayCommand Advance { get; }
    public RelayCommand Refresh { get; }

    public ShopViewModel(IProductService products,IOrderService orders,Client? client)
    {
        this.products = products;
        this.orders = orders;
        this.client = client;
        Categories = products.GetAllCategories().ToList();
        Filters = [new ProductCategory { Name="Все категории" }, ..Categories];
        Add = new RelayCommand(id => Change((int)id!,1));
        Less = new RelayCommand(id => Change((int)id!,-1));
        Remove = new RelayCommand(id => Change((int)id!,0));
        Buy = new RelayCommand(Checkout,()=>Cart.Count>0 && Customer);
        Edit = new RelayCommand(item=>Fill((Product)item!));
        NewProduct = new RelayCommand(()=>Fill(null));
        Save = new RelayCommand(SaveProduct);
        Advance = new RelayCommand(Next,()=>Admin && SelectedOrder?.Current is OrderStatusEnum.Created or OrderStatusEnum.ProcessingSubmitted);
        Refresh = new RelayCommand(()=>Reload("Данные обновлены"));
        Fill(null);
        Reload("");
    }

    void Reload(string message)
    {
        var oldId=SelectedOrder?.Id;
        catalog=products.GetAllProducts().ToList();
        var rows=client==null ? orders.All() : orders.Mine(client.Id);
        History=rows.Select(o=>new OrderView(o)).ToList();
        SelectedOrder=History.FirstOrDefault(x=>x.Id==oldId) ?? History.FirstOrDefault();
        SyncCart();
        Notify(message);
    }

    void Notify(string message)
    {
        Notice=message;
        OnPropertyChanged(string.Empty);
    }

    void Change(int id,int delta)
    {
        if(Admin) return;
        var item=catalog.Single(p=>p.Id==id);
        int count=delta==0 ? 0 : basket.GetValueOrDefault(id)+delta;
        if(delta>0 && count>item.Stock) { Notify("Достигнут доступный остаток."); return; }
        if(count<=0) basket.Remove(id);
        else basket[id]=count;
        SyncCart();
        Notify(delta>0 ? $"{item.Name} · в корзине {count} шт." : "Корзина обновлена");
    }

    void SyncCart()
    {
        Cart.Clear();
        foreach(var id in basket.Keys.ToList())
        {
            var p=catalog.SingleOrDefault(p=>p.Id==id);
            if(p==null) { basket.Remove(id); continue; }
            Cart.Add(new OrderProductDto { ProductId=id, Name=p.Name, Price=p.CurrentPrice, Count=basket[id] });
        }
    }

    void Checkout()
    {
        if(client==null || Cart.Count==0) return;
        if(MessageBox.Show($"{Total}\nАдрес: {client.Address}\nОформить заказ?", "Подтверждение",
            MessageBoxButton.YesNo, MessageBoxImage.Question)!=MessageBoxResult.Yes) return;
        int id;
        try { id=orders.Checkout(client.Id,Cart); }
        catch(InvalidOperationException ex) { Reload(ex.Message+" Данные обновлены."); return; }
        basket.Clear();
        Cart.Clear();
        SelectedOrder=null;
        Notify($"Заказ №{id} создан");
        Reload(Notice);
    }

    void Fill(Product? product)
    {
        selectedId=product?.Id ?? 0;
        stockVersion=product?.LastCount?.Id ?? 0;
        Title=product?.Name ?? "";
        Description=product?.Description ?? "";
        EditCategory=Categories.FirstOrDefault(c=>c.Id==product?.Category.Id) ?? Categories.FirstOrDefault();
        Price=product?.CurrentPrice.ToString("0.##") ?? "";
        Stock=product?.Stock.ToString() ?? "";
        Notify("");
    }

    void SaveProduct()
    {
        if (!Admin || EditCategory==null) return;
        if (!decimal.TryParse(Price.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var amount)
            || amount<=0 || !int.TryParse(Stock,out var qty) || qty<0)
        {
            Notify("Введите положительную цену и целый остаток от нуля.");
            return;
        }
        var previous=catalog.FirstOrDefault(p=>p.Id==selectedId);
        var p=new Product { Id=selectedId, Name=Title.Trim(), Description=Description.Trim(), Category=EditCategory,
            ExpectedStockId=stockVersion };
        if (previous?.CurrentPrice!=amount) p.Prices=[new ProductPrice { Price=amount }];
        if (previous?.Stock!=qty) p.Counts=[new ProductCount {Count=qty,ChangeReason="Изменение в панели"}];
        if(selectedId==0) products.CreateProduct(p);
        else products.UpdateProduct(p);
        Fill(null);
        Reload($"Сохранено · {p.Name}");
    }

    void Next()
    {
        if(!Admin || SelectedOrder==null) return;
        orders.Advance(SelectedOrder.Id,SelectedOrder.Current);
        Reload("Статус заказа обновлён");
    }
}

public record OrderView(OrderDto Data)
{
    public int Id => Data.Id;
    public string Number => $"№ {Id}";
    public string Date => Data.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy  HH:mm");
    public OrderStatusEnum Current => Data.Status.LastOrDefault()?.Status ?? OrderStatusEnum.None;
    public string State => Current switch
    {
        OrderStatusEnum.Created => "Создан",
        OrderStatusEnum.ProcessingSubmitted => "В обработке",
        OrderStatusEnum.Approved => "Подтверждён",
        _ => Current.ToString()
    };
}
