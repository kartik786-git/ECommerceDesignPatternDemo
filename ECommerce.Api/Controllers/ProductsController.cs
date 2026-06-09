using ECommerce.Core.Behavioral;
using ECommerce.Core.Creational;
using ECommerce.Core.Data;
using ECommerce.Core.Repositories;
using ECommerce.Core.Structural;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _unitOfWork.Products.GetAllAsync();

            // --- 11. FLYWEIGHT ---
            var flyweightFactory = new FlyweightFactory();
            var sharedMetadata = flyweightFactory.GetMetadata("Electronics",
                "cdn.host/images/elec.png");
            // --- 16. ITERATOR ---
            var binCollection = new WarehouseBinCollection();
            var binLogs = new List<string>();
            foreach (var bin in binCollection) binLogs.Add(bin);

            // --- 23. VISITOR ---
            var sampleAudit = new AuditableProduct { Name = "Audit Sample", UnitCost = 100m };
            var taxAuditor = new FinancialAuditVisitor();
            sampleAudit.Accept(taxAuditor);

            return Ok(new
            {
                Message = "Catalog loaded successfully using Flyweight caching, Iterator routes, and Visitor auditing.",
                Products = products,
                SharedCategory = sharedMetadata,
                WarehouseRoutes = binLogs
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            // --- 12. PROXY ---
            IProductDetailsQuery productQueryProxy = new ProxyProductDetailsQuery();
            var systemDescription = productQueryProxy.GetDescription(id);

            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return NotFound($"Product with ID {id} does not exist inside the repository.");

            return Ok(new
            {
                Message = "Detailed item profile fetched securely through the proxy cache guard.",
                Product = product,
                DescriptionInfo = systemDescription
            });
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> ProcessCheckout([FromQuery] string gateway, [FromQuery] string couponCode)
        {
            // --- 1. SINGLETON ---

            var currentTax = AppSettings.Instance.TaxRate;

            // --- 2. FACTORY METHOD ---

            var paymentProcessor = PaymentProcessorFactory.GetProcessor(gateway);
            paymentProcessor.Process(250.00m);

            // --- 4. BUILDER ---

            var builtInvoice = new OrderInvoiceBuilder()
           .SetCustomer("CUSTOMER-102")
           .AddItem("Premium Laptop")
           .SetTotal(250m)
           .ApplyPromo(couponCode)
           .Build();

            // --- 15. INTERPRETER ---

            ICouponExpression couponChecker = new ContainsExpression("WINTER");
            bool codeIsValid = couponChecker.Interpret(couponCode);

            var newOrder = new DbOrder { CustomerId = "CUSTOMER-102", TotalAmount = 250m * (1 + currentTax) };
            await _unitOfWork.Orders.AddAsync(newOrder);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                Message = "Checkout transaction submitted. Persistent record updated via Unit of Work.",
                OrderStatus = "Committed to SQL Database",
                Invoice = builtInvoice,
                CouponApplied = codeIsValid
            });
        }

        [HttpPut("logistics")]
        public IActionResult UpdateLogistics([FromQuery] string channelType)
        {
            // --- 3. ABSTRACT FACTORY ---
            ILofisticsDocsFactory logisticsFactory = new InternationalLogisticsFactory();
            var customsLabel = logisticsFactory.CreateLabel();

            // --- 6. ADAPTER ---
            IShippingService legacyAdapter = new ShippingAdapter();
            legacyAdapter.Ship("456 Industrial Way", "10001");

            // --- 7. BRIDGE ---
            IVendorNotificationChannel infrastructureMedium = channelType.ToLower() == "sms" ? new SmsChannel() : new EmailChannel();
            OrderNotification alertSystem = new UrgentNotification(infrastructureMedium);
            alertSystem.Notify();

            // --- 22. TEMPLATE METHOD ---
            InvoiceExporter documentPipeline = new ExcelInvoiceExporter();
            documentPipeline.ExportPipeline();

            return Ok(new { Message = "Supply chain configuration evaluated through decoupled bridge protocols.", LogisticsSystem = "Updated", ActiveLabel = customsLabel.GetSpecs() });
        }

        [HttpPost("bundle-simulation")]
        public IActionResult RunBundleSimulation()
        {
            // --- 5. PROTOTYPE ---
            var templateCart = new PredefinedCartTemplate { Tier = "Gold" };
            templateCart.DefaultItems.Add("Baseline Warranty Document");
            var activeClonedCart = (PredefinedCartTemplate)templateCart.Clone();


            // --- 8. COMPOSITE ---
            var itemKit = new BundleProduct();
            itemKit.Add(new SimpleProduct("Wireless Mouse", 50m));
            itemKit.Add(new SimpleProduct("Desk Mat", 20m));


            // --- 9. DECORATOR ---
            IOrderService orderPipeline = new BaseOrderService(); 
            orderPipeline = new GiftWrapDecorator(orderPipeline);

            return Ok(new
            {
                Message = "Marketing bundle configurations compiled via Composite mapping and Prototype replication.",
                ClonedCartItemsCount = activeClonedCart.DefaultItems.Count,
                ComboPrice = itemKit.GetPrice(),
                DecoratedPipelineTotal = orderPipeline.CalculateTotal()
            });
        }

        [HttpPost("state-workflow")]
        public IActionResult AdvanceWorkflow()
        {
            // --- 10. FACADE ---
            var swiftCheckoutFacade = new CheckoutManagerFacade();
            swiftCheckoutFacade.CompleteCheckout("USR-99", "Pro Stand", 999m);

            // --- 13. CHAIN OF RESPONSIBILITY ---
            var authStep = new AuthValidator();
            var inventoryStep = new StockValidator();
            authStep.SetNext(inventoryStep);
            bool validationResult = authStep.Validate(new ValidationContext("Pro Stand", 1, true));

            // --- 20. STATE ---
            var lifecycleTracker = new OrderContext();
            lifecycleTracker.Request();

            return Ok(new
            {
                Message = "State workflow advanced safely under unified Facade monitoring controls.",
                PipelineAllowed = validationResult,
                WorkflowProgress = "Advanced Successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DiscontinueProduct(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return NotFound($"Target catalogue item matching reference ID {id} does not exist inside our repository.");

            // --- 14. COMMAND ---

            ICartCommand destructiveAction = new AddItemCommand();
            destructiveAction.Execute();

            // --- 17. MEDIATOR ---

            var communicationHub = new CentralOrderHub();
            communicationHub.DistributeStatusEvent($"Warning: Catalog item {id} removed.");

            // --- 18. MEMENTO ---
            var memoryCart = new OriginatorCart { CurrentState = $"Product_{id}_PreDelete" };
            var recoveryPoint = memoryCart.Save();

            // --- 19. OBSERVER ---
            var alertsDispatcher = new BackInStockNotifier();
            alertsDispatcher.NotifyAll(product.Name);


            // --- 21. STRATEGY ---
            IShippingCalculationStrategy evaluationEngine = product.Price > 500 ? new ExpressStrategy() : new GroundStrategy();
            decimal estimatedRefundCost = evaluationEngine.Compute(10m);

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                Resolution = $"Product '{product.Name}' removed from catalog database records.",
                MementoStoredBackup = recoveryPoint.SerializedState,
                StrategyCompensationCharge = estimatedRefundCost
            });
        }
    }
}
