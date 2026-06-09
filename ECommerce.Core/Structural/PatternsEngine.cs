using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Structural
{
    public class LegacyErpShipping { public void ShipToAddress(string csvData) => Console.WriteLine($"Legacy ERP routing: {csvData}"); }
    
    // --- 6. ADAPTER ---
    public interface IShippingService { void Ship(string address, string zip); }
    public class ShippingAdapter : IShippingService
    {
        private readonly LegacyErpShipping _legacyErp = new();
        public void Ship(string address, string zip) => _legacyErp.ShipToAddress($"{address}, {zip}");
    }

    public interface IVendorNotificationChannel { void SendRaw(string msg); }
    public class EmailChannel : IVendorNotificationChannel { public void SendRaw(string msg) => Console.WriteLine($"Email Channel: {msg}"); }
    public class SmsChannel : IVendorNotificationChannel { public void SendRaw(string msg) => Console.WriteLine($"SMS Channel: {msg}"); }

    // --- 7. BRIDGE ---


    public abstract class OrderNotification
    {
        protected IVendorNotificationChannel _channel;
        protected OrderNotification(IVendorNotificationChannel channel) => _channel = channel;
        public abstract void Notify();
    }
    public class UrgentNotification : OrderNotification
    {
        public UrgentNotification(IVendorNotificationChannel ch) : base(ch) { }
        public override void Notify() => _channel.SendRaw("URGENT: Order item dispatch delayed.");
    }

    public interface ICatalogComponent { decimal GetPrice(); string GetName(); }
    public class SimpleProduct : ICatalogComponent
    {
        private readonly string _name; private readonly decimal _price;
        public SimpleProduct(string name, decimal price) { _name = name; _price = price; }
        public string GetName() => _name;
        public decimal GetPrice() => _price;
    }

    // --- 8. COMPOSITE ---
    // WHAT: Composes objects into tree structures to represent part-whole hierarchies.
    // WHY: Treats individual stock SKUs and combined bundles uniformly.
    // REAL USE CASE: Managing catalog configurations where items can be individual
    // products or bundle packages containing multiple products.
    public class BundleProduct : ICatalogComponent
    {
        private readonly List<ICatalogComponent> _subComponents = new();
        public void Add(ICatalogComponent item) => _subComponents.Add(item);
        public string GetName() => "Holiday Package Bundle";
        public decimal GetPrice()
        {
            decimal total = 0;
            foreach (var item in _subComponents) total += item.GetPrice();
            return total * 0.9m; // 10% bundle discount
        }
    }
    // --- 9. DECORATOR ---

    public interface IOrderService { decimal CalculateTotal(); }
    public class BaseOrderService : IOrderService { public decimal CalculateTotal() => 100.00m; }

    public abstract class OrderDecorator : IOrderService
    {
        protected readonly IOrderService _order;
        protected OrderDecorator(IOrderService order) => _order = order;
        public virtual decimal CalculateTotal() => _order.CalculateTotal();
    }
    public class GiftWrapDecorator : OrderDecorator
    {
        public GiftWrapDecorator(IOrderService ord) : base(ord) { }
        public override decimal CalculateTotal() => base.CalculateTotal() + 5.99m;
    }

    public class InventoryModule { public bool Check(string item) => true; }
    public class AccountModule { public void DeductFunds(string usr, decimal amt) => Console.WriteLine("Funds Deducted."); }
    public class LogisticsModule { public void ArrangePickup() => Console.WriteLine("Courier Pick Assigned."); }


    // --- 10. FACADE ---
    public class CheckoutManagerFacade
    {
        private readonly InventoryModule _inv = new();
        private readonly AccountModule _acc = new();
        private readonly LogisticsModule _log = new();

        public void CompleteCheckout(string user, string item, decimal cost)
        {
            if (_inv.Check(item))
            {
                _acc.DeductFunds(user, cost);
                _log.ArrangePickup();
            }
        }
    }

    public class SharedCategoryMetadata
    {
        public string CategoryName { get; init; } = string.Empty;
        public string ImageUrl { get; init; } = string.Empty;
    }

    // --- 11. FLYWEIGHT ---
    public class FlyweightFactory
    {
        private readonly Dictionary<string, SharedCategoryMetadata> _cache = new();
        public SharedCategoryMetadata GetMetadata(string key, string url)
        {
            if (!_cache.ContainsKey(key)) _cache[key] = new SharedCategoryMetadata { CategoryName = key, ImageUrl = url };
            return _cache[key];
        }
    }

    public interface IProductDetailsQuery { string GetDescription(int id); }
    public class RealProductDetailsQuery : IProductDetailsQuery { public string GetDescription(int id) => "Deep database details extraction."; }

    // --- 12. PROXY ---

    public class ProxyProductDetailsQuery : IProductDetailsQuery
    {
        private readonly RealProductDetailsQuery _realQuery = new();
        private readonly Dictionary<int, string> _memoryCache = new();

        public string GetDescription(int id)
        {
            if (!_memoryCache.ContainsKey(id)) _memoryCache[id] = _realQuery.GetDescription(id);
            return $"[Cached Content proxy-secured] {_memoryCache[id]}";
        }
    }
}
