using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Core.Behavioral
{
    // --- 13. CHAIN OF RESPONSIBILITY ---

    public record ValidationContext(string Item, int Qty, bool IsAuthenticated);

    public abstract class OrderValidator
    {
        protected OrderValidator? Next;
        public void SetNext(OrderValidator nextHandler) => Next = nextHandler;
        public abstract bool Validate(ValidationContext ctx);
    }
    public class AuthValidator : OrderValidator
    {
        public override bool Validate(ValidationContext ctx) => ctx.IsAuthenticated ? (Next?.Validate(ctx) ?? true) : false;
    }
    public class StockValidator : OrderValidator
    {
        public override bool Validate(ValidationContext ctx) => ctx.Qty <= 10 ? (Next?.Validate(ctx) ?? true) : false;
    }

    // --- 14. COMMAND ---

    public interface ICartCommand { void Execute(); void Undo(); }
    public class AddItemCommand : ICartCommand
    {
        public void Execute() => Console.WriteLine("Committed to database.");
        public void Undo() => Console.WriteLine("Rolled back item additions.");
    }

    // --- 15. INTERPRETER ---
    public interface ICouponExpression { bool Interpret(string contextStr); }
    public class ContainsExpression : ICouponExpression
    {
        private readonly string _matchWord;
        public ContainsExpression(string word) => _matchWord = word;
        public bool Interpret(string contextStr) => contextStr.Contains(_matchWord);
    }


    // --- 16. ITERATOR ---
    public class WarehouseBinCollection
    {
        private readonly string[] _bins = { "Bin A1", "Bin B4", "Bin C9" };
        public IEnumerator<string> GetEnumerator() { foreach (var bin in _bins) yield return bin; }
    }

    // --- 17. MEDIATOR ---
    public class CentralOrderHub
    {
        public void DistributeStatusEvent(string status) => Console.WriteLine($"Hub broadcast message received: '{status}'.");
    }

    public record CartSnapshot(string SerializedState);

    // --- 18. MEMENTO ---
    public class OriginatorCart
    {
        public string CurrentState { get; set; } = string.Empty;
        public CartSnapshot Save() => new(CurrentState);
        public void Restore(CartSnapshot snap) => CurrentState = snap.SerializedState;
    }

    public interface IInventoryObserver { void UpdateStockAlert(string item); }

    // --- 19. OBSERVER ---

    public class BackInStockNotifier
    {
        private readonly List<IInventoryObserver> _observers = new();
        public void Attach(IInventoryObserver obs) => _observers.Add(obs);
        public void NotifyAll(string item) => _observers.ForEach(o => o.UpdateStockAlert(item));
    }

    // --- 20. STATE ---

    public interface IOrderState { void Advance(OrderContext ctx); }

    public class OrderContext { public IOrderState Current { get; set; } = new ProcessingState(); public void Request() => Current.Advance(this); }
    public class ProcessingState : IOrderState { public void Advance(OrderContext c) => c.Current = new ShippedState(); }
    public class ShippedState : IOrderState { public void Advance(OrderContext c) => Console.WriteLine("Package is already delivered."); }

    // --- 21. STRATEGY ---

    public interface IShippingCalculationStrategy { decimal Compute(decimal weight); }
    public class GroundStrategy : IShippingCalculationStrategy { public decimal Compute(decimal w) => w * 1.5m; }
    public class ExpressStrategy : IShippingCalculationStrategy { public decimal Compute(decimal w) => w * 5.0m; }

    // --- 22. TEMPLATE METHOD ---
    public abstract class InvoiceExporter
    {
        public void ExportPipeline() { GenerateHeader(); WriteBody(); SignDocument(); }
        protected void GenerateHeader() => Console.WriteLine("Header Created.");
        protected abstract void WriteBody();
        private void SignDocument() => Console.WriteLine("Crypto Seal Affixed.");
    }
    public class ExcelInvoiceExporter : InvoiceExporter { protected override void WriteBody() => Console.WriteLine("Writing Excel cells data content streams."); }

    public interface ICatalogElement { void Accept(ICatalogVisitor visitor); }
    public interface ICatalogVisitor { void Visit(AuditableProduct prod); }

    public class AuditableProduct : ICatalogElement
    {
        public string Name { get; init; } = string.Empty;
        public decimal UnitCost { get; init; }
        public void Accept(ICatalogVisitor visitor) => visitor.Visit(this);
    }
    // --- 23. VISITOR ---
    public class FinancialAuditVisitor : ICatalogVisitor
    {
        public void Visit(AuditableProduct prod) => Console.WriteLine($"Tax margins processed for {prod.Name}: ${prod.UnitCost * 0.15m}.");
    }
}
