using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Creational
{
    // --- 1. SINGLETON ---
    public sealed class AppSettings
    {
        private static readonly Lazy<AppSettings> _instance = new(() => new AppSettings());
        public static AppSettings Instance => _instance.Value;

        private AppSettings() { }
        public string DefaultCurrency { get; set; } = "USD";
        public decimal TaxRate { get; set; } = 0.08m;
    }

    public interface IPaymentProcessor { void Process(decimal amount); }
    public class StripeProcessor : IPaymentProcessor { public void Process(decimal amount) => Console.WriteLine($"Stripe charged ${amount}"); }
    public class PayPalProcessor : IPaymentProcessor { public void Process(decimal amount) => Console.WriteLine($"PayPal processed ${amount}"); }

    // --- 2. FACTORY METHOD ---

    public static class PaymentProcessorFactory
    {
        public static IPaymentProcessor GetProcessor(string method) => method.ToLower() switch
        {
            "stripe" => new StripeProcessor(),
            "paypal" => new PayPalProcessor(),
            _ => throw new ArgumentException("Invalid Gateway Chosen")
        };
    }

    public interface IDeliveryLabel { string GetSpecs(); }
    public interface INotificationSlip { string GetText(); }
    public class DomesticLabel : IDeliveryLabel { public string GetSpecs() => "Domestic Ground Stamp"; }
    public class DomesticSlip : INotificationSlip { public string GetText() => "Shipped via domestic network."; }
    public class InternationalLabel : IDeliveryLabel { public string GetSpecs() => "Customs Declaration Form 2976"; }
    public class InternationalSlip : INotificationSlip { public string GetText() => "Cross-border routing slip attached."; }

    // --- 3. ABSTRACT FACTORY ---

    public interface ILofisticsDocsFactory
    {
        IDeliveryLabel CreateLabel();
        INotificationSlip CreateSlip();
    }

    public class DomesticLogisticsFactory : ILofisticsDocsFactory
    {
        public IDeliveryLabel CreateLabel() => new DomesticLabel();
        public INotificationSlip CreateSlip() => new DomesticSlip();
    }

    public class InternationalLogisticsFactory : ILofisticsDocsFactory
    {
        public IDeliveryLabel CreateLabel() => new InternationalLabel();
        public INotificationSlip CreateSlip() => new InternationalSlip();
    }

    public class OrderInvoice
    {
        public string CustomerId { get; set; } = string.Empty;
        public List<string> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string PromoCode { get; set; } = string.Empty;
    }


    // --- 4. BUILDER ---

    public class OrderInvoiceBuilder
    {
        private readonly OrderInvoice _invoice = new();
        public OrderInvoiceBuilder SetCustomer(string id) { _invoice.CustomerId = id; return this; }
        public OrderInvoiceBuilder AddItem(string name) { _invoice.Items.Add(name); return this; }
        public OrderInvoiceBuilder SetTotal(decimal total) { _invoice.TotalAmount = total; return this; }
        public OrderInvoiceBuilder ApplyPromo(string code) { _invoice.PromoCode = code; return this; }
        public OrderInvoice Build() => _invoice;
    }

    public interface IShoppingCartCloneable { IShoppingCartCloneable Clone(); }


    // --- 5. PROTOTYPE ---

    public class PredefinedCartTemplate : IShoppingCartCloneable
    {
        public List<string> DefaultItems { get; set; } = new();
        public string Tier { get; set; } = "Standard";

        public IShoppingCartCloneable Clone() => new PredefinedCartTemplate
        {
            DefaultItems = new List<string>(this.DefaultItems),
            Tier = this.Tier
        };
    }
}
