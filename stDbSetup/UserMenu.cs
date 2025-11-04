// See https://aka.ms/new-console-template for more information

using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.IdentityModel.Tokens;

using stDbSetup;

internal class UserMenu : Menu<ItemHeader>
{
    protected override bool _isDetailedMode { get => base._isDetailedMode; set => base._isDetailedMode = value; }
    IDelistItem _delist;
    private ItemPurchase? _itemPurchase;
    public Client? _client;
    private int _selectedItemIndex = -1;
    private DisplayDetails _displayDetailed;
    private bool _isViewPurchaseHistory = false;
    private ItemHeader _selectedItem;
    private List<ShippingCarriers> _shippingCarriers;
    public UserMenu(ItemsDisplayContext<ItemHeader> context, Client? client, IEnumerable<ShippingCarriers> shippingCarriers)
    {
        _itemsDisplayContext = context;
        _client = client;
        _shippingCarriers = [];
        _shippingCarriers.AddRange(shippingCarriers);
        _itemPurchase = new ItemPurchase(new ItemsDbContext(), _client.User);
    }
    public UserMenu()
    {

    }
    private string? _shippingCarrier;
    private string? _shippingAddress;
    private decimal _shippingCost = 0m;
    private decimal _discountPercent = 0m;
    private async Task ShowCartMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("YOUR CART ITEMS:\n");

            if (_client.ShoppingCart.Items.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
            }
            else
            {
                decimal totalItemsPrice = 0.0m;
                foreach (var cartItem in _client.ShoppingCart.Items)
                {
                    decimal itemPrice = (decimal)cartItem.Item.UnitPrice * cartItem.Quantity;
                    totalItemsPrice += itemPrice;
                    Console.WriteLine(
                        $"{cartItem.Item.Item.ItemName}  " +
                        $"x{cartItem.Quantity} @ ${cartItem.Item.UnitPrice} each = ${itemPrice}"
                    );
                }
                Console.WriteLine($"\nCurrent cart subtotal (no discount/shipping yet): ${totalItemsPrice}");
            }
            if (!_isViewPurchaseHistory)
            {
                Console.WriteLine();
                Console.WriteLine("Options in Cart:");
                Console.WriteLine("[V] to View Purchase History");
                Console.WriteLine("[A] Add (Apply) Discount Code");
                Console.WriteLine("[D] Set Shipping Info");
                Console.WriteLine("[B] Buy (Checkout)");
                Console.WriteLine("[R] Return to Main Menu");
                Console.WriteLine("[C] To Clear Cart");
                Console.WriteLine("[Q] To Change Quantity");
                Console.WriteLine("[F] To DelistItem");
            }
            else
            {
                Console.WriteLine("[V] To Select Detailed View of Purchase");
                Console.WriteLine("[R] Return to Main Menu");
            }
            
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.A:
                    ApplyDiscountCode();
                    break;
                case ConsoleKey.D:
                    SetShippingInfo(_shippingCarriers);
                    break;
                case ConsoleKey.B:
                    await BuyCartAsync();
                    break;
                case ConsoleKey.R:
                    return;
                case ConsoleKey.C:
                    _client.ClearCart();
                    break;
                case ConsoleKey.V:
                    await DisplayHistory();
                    break;
                case ConsoleKey.Q:
                    ChangeItemQuantity();
                    break;
                case ConsoleKey.F:
                    await Deslit();
                    break;
              
            }
        }
    }

    private async Task Deslit()
    {
        var ctx = new ItemsDbContext();
        if (this._client is null || !this._client.IsSignedIn)
        {
            Console.WriteLine("Must be signed in as Seller to delist");
            Console.ReadKey(true);
            return;
        }
        var seller = await ctx.Sellers.Where(x => x.User.Id == _client.User.Id || x.User.UserPhoneNumber == _client.User.UserPhoneNumber)
            .Include(x=> x.User)
            .SingleAsync();
        var delist = new ItemDelist(ctx);
        if (seller is not null)
        {
             await delist.DelistAsync(seller);
        }
        else
        {
            Console.WriteLine("User is not Seller");
            Console.ReadKey(true);
        }
    }
    
    private async Task RegisterUser()
    {
        if (_client is not null &&
            _client.IsSignedIn)
            return;
        try
        {
            var ctx = new ItemsDbContext();
            var create = new CreateUser(ctx);
            bool seller = CreationHelpers.InputForFieldKey("Do you want to register as a seller?");
            var user = await create.CreateNewUser(seller);
        }
        catch(Exception exc)
        {
            Console.WriteLine("Something Went Wrong..");
            Console.WriteLine(exc.Message);
            Console.ReadKey(true);
        }
    }

    private void ChangeItemQuantity()
    {
        Console.ReadLine();
        Console.WriteLine("[Q] to Select Item");
        var res = Console.ReadLine();
        int parsed = 0;
        if (int.TryParse(res, out parsed))
        {
            int parsedamount = 0;
            Console.WriteLine("Insert new amount");
            var amount = Console.ReadLine();
            if (int.TryParse(amount, out parsedamount)
                && parsed < _client.ShoppingCart.Items.Count)
            {
                if (parsedamount > 0)
                {
                    _client.ShoppingCart.Items.ElementAt(parsed).Quantity = parsedamount;
                    Console.WriteLine("Adjusted, Returning to cart");
                    Console.ReadKey(true);
                }
                else
                {
                    _client.ShoppingCart.Remove(parsed);
                    var elem = _client.ShoppingCart.Items.ElementAt(parsed);
                    Console.WriteLine($"{elem.Item.PostTitle}: Removed");
                }
            }
        }
    }
    private async Task DisplayHistory()
    {
        ItemsDisplayContext<OrderDetails>? historyContext = null;
        Console.Clear();
        ConsoleKey key = new();
        while (!(key == ConsoleKey.B))
        {
            if (_isViewPurchaseHistory)
                ViewDetailedPurchaseHistory(historyContext);
            if (historyContext is not null)
                historyContext.DisplayCurrentPage(true);
            historyContext = await ViewPurchaseHistory();
            Console.WriteLine("[B] To Leave");
            var res = Console.ReadKey(true);
            Console.WriteLine("Select Order to View");
            key = res.Key;
        }
    }
    private void ViewDetailedPurchaseHistory(ItemsDisplayContext<OrderDetails> viewContext)
    {
        if (viewContext is null)
        {
            Console.WriteLine("No Items To display, press any key to exit");
            Console.ReadKey(true);
            return;
        }
        int parsed = 0;
        var input = Console.ReadLine();
        if (!int.TryParse(input, out parsed))
        {
            Helpers.ExceptionMessage("Input needs to be a Number");
            Console.ReadKey(true);
        }
        OrderDetails? item = null;
        if (parsed <= viewContext.DisplayItemsCount - 1 && parsed > -1)
        {
            item = viewContext.GetItem(parsed);
            Console.Clear();
            var detailedContext = new ItemsDisplayContext<OrderDetails>();
            detailedContext.AddItem(new DisplayDetails(item));
            detailedContext.DisplayCurrentPage(true);
            Console.WriteLine("Press Any Key to Exit");
            Console.ReadKey(true);
        }
        else
        {
            Console.WriteLine("Input incorrect Try again.");
            Console.ReadKey(true);
            ViewDetailedPurchaseHistory(viewContext);
        }
    }
    private async Task<ItemsDisplayContext<OrderDetails>>? ViewPurchaseHistory()
    {
        if (_client is null)
            return null;

        var purchaseHistory = await _itemPurchase.GetOrderHistory(this._client.User);
        Console.Clear();
        var historyDisplayContext = new ItemsDisplayContext<OrderDetails>();
        if (purchaseHistory.Count > 0)
        {
            foreach(var history in purchaseHistory)
                historyDisplayContext.AddItem(new DisplayDetails(history));
            this._isViewPurchaseHistory = true;
            historyDisplayContext.DisplayCurrentPage(false);
            Console.WriteLine("[V] To Select Item into Detailed View");

            return historyDisplayContext;
        }
        Console.WriteLine("Nothing Purched, Press Any Key to Continue");
        Console.ReadKey(true);
        return null;
    }
    private void ApplyDiscountCode()
    {
        Console.Clear();
        Console.Write("Enter discount code (leave empty to cancel): ");
        var code = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(code))
        {
            Console.WriteLine("No code entered. No discount applied.");
        }
        else
        {
            if (code.Equals("PROMO20", StringComparison.OrdinalIgnoreCase))
            {
                _discountPercent = 0.20m;
                Console.WriteLine("Discount of 20% applied!");
            }
            else
            {
                Console.WriteLine("Invalid or unrecognized code. No discount applied.");
            }
        }
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }
    // Prompt user for shipping carrier, address, and cost
    private void SetShippingInfo(IEnumerable<ShippingCarriers> carriers)
    {
        Console.Clear();
        Console.WriteLine("Set Shipping Information:\n");
        int i = 0;
        foreach (var carrier in carriers)
        {
            string delT = string.Empty;
            i++;
            if (carrier.DeliveryTypes is not null)
                foreach (var delType in carrier.DeliveryTypes)
                {
                    delT += "\t\t" + delType.Name + "\n";
                }
            Console.WriteLine($"[{i}] {carrier.Name}" + ((delT != string.Empty) ? "\n\toffers: {delT}" : string.Empty));
        }
        var shippSelection = Console.ReadLine();
        if (!int.TryParse(shippSelection, out i))
        {
            Console.WriteLine("Carrier not selected");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey(true);
            return;
        }
        _shippingCarrier = carriers.ElementAt(i - 1).Name;

        Console.Write("Enter shipping address: ");
        var addressInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(addressInput))
        {
            Console.WriteLine("Must provide a shipping address. ");
        }
        _shippingAddress = addressInput;
        Random rand = new();
        _shippingCost = rand.Next(10, 150);
        Console.Write($"Your Shipping will cost{_shippingCost}$");

        Console.WriteLine($"\nCarrier: {_shippingCarrier}");
        Console.WriteLine($"Address: {_shippingAddress}");
        Console.WriteLine($"Shipping Cost: {_shippingCost}");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
    }
    private string? ChoosePaymentMethod()
    {
        List<string> checkout = ["Invoice", "Card"];
        int i = 0;
        Console.Clear();
        foreach (var type in checkout)
        {
            Console.WriteLine($"[{i}]: Checkout Options: \t" + type);
            i++;
        }
        var checkoutInput = Console.ReadLine();

        if (!int.TryParse(checkoutInput, out i))
        {
            Console.WriteLine("Method Unselected");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey(true);
            return null;
        }
        switch (i)
        {
            case 0:
                Console.WriteLine($"{checkout[i]} Selected");
                return InsertPaymentDetails(PaymentOption.Invoice);
            case 1:
                Console.WriteLine($"{checkout[i]} Selected");
                return InsertPaymentDetails(PaymentOption.Card);
        }
        return null;
    }
    enum PaymentOption { Invoice, Card }
    private string? InsertPaymentDetails(PaymentOption option)
    {
        string _PaymentOptionSummary;
        switch (option)
        {
            case PaymentOption.Invoice:
                Console.Clear();
                Console.WriteLine("Insert Address: ");
                var address = Console.ReadLine();
                if (address is null)
                {
                    Console.WriteLine("Address not filled out");
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey(true);
                    return null;
                }
                _PaymentOptionSummary = "You chose to pay with: " + PaymentOption.Invoice.ToString() + " " + address;
                return _PaymentOptionSummary;
            case PaymentOption.Card:
                Console.Clear();
                Console.WriteLine("Insert Card Details");
                var card = Console.ReadLine();
                if (card is null)
                {
                    Console.WriteLine("Card not filled out, returning");
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey(true);
                    return null;
                }
                _PaymentOptionSummary = "You chose to pay with: " + PaymentOption.Card.ToString() + " " + card;
                Console.ReadKey(true);
                return _PaymentOptionSummary;
        }
        return null;
    }
    private async Task BuyCartAsync()
    {
        Console.Clear();
        if (_client.ShoppingCart.Items.Count == 0)
        {
            Console.WriteLine("Your cart is empty. Nothing to buy.");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey(true);
            return;
        }
        if (_shippingCarrier is null
            || _shippingCarrier == string.Empty
            || _shippingAddress is null
            || _shippingAddress == string.Empty)
        {
            Console.WriteLine("You must select a shipping carrier and address");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey(true);
            return;
        }
        string? paymentMethod;
        if ((paymentMethod = ChoosePaymentMethod()) is null)
        {
            Console.Clear();
            Console.WriteLine(" You must select Payment method to continue");
            Console.ReadKey(true);
            return;
        }
        var ctx = new ItemsDbContext();
        var usr = await ctx.Users.Where(x => x.Id == _client.User.Id)
            .Include(x => x.Locations)
                .ThenInclude(x => x.Country)
            .FirstAsync();
        var cntr = await ctx.Countries.Where(x => x.Id == _client.CurrentCountry.Id).FirstAsync();

        Location loc = new Location()
        {
            Adress = _shippingAddress,
            Country = cntr
        };
        if (!_client.User.Locations.Any(x => x.Adress == _shippingAddress))
        {
            usr.Locations.Add(loc);
            ctx.Update(usr);
            await ctx.SaveChangesAsync();
        }
        loc = (await ctx.Locations.Where(x => x.Adress == _shippingAddress && x.Country.Id == _client.CurrentCountry.Id).ToListAsync()).First();
        var carriers = await ctx.ShippingCarriers.Where(x => x.Name == _shippingCarrier).FirstAsync();
        var cartItems = await ctx.ItemHeaders.Where(x => _client.ShoppingCart
        .Items
        .Select(x => x.Item.Id)
        .Contains(x.Id))
            .Include(x => x.Locations)
            .Include(x => x.RegisteredVATs)
                .ThenInclude(x => x.Country)
        .Include(x=> x.Item)
            .ToListAsync();
        var itemPurchase = new ItemPurchase(ctx, _client.User);
        var quants = _client.GetQuantities();
        Dictionary<ItemHeader, int> workQuants = new();
        foreach (var i in quants)
        {
            workQuants.Add(cartItems.Where(x => x.Id == i.Key.Id).First(), i.Value);

        }
        var res = await itemPurchase.InitAsync(
            ctx,
            cartItems,
            usr,
            carriers,
            loc,
            string.Empty,
            workQuants);
        if (res is null)
        {
            Helpers.ExceptionMessage("Purchase Unsuccessfull");
            return;
        }
        _itemPurchase = res;
        Console.WriteLine("PURCHASE SUMMARY:\n");

        decimal totalItemsPrice = 0.0m;
        foreach (var cartItem in _client.ShoppingCart.Items)
        {
            decimal itemTotal = (decimal)cartItem.Item.UnitPrice * cartItem.Quantity;
            totalItemsPrice += itemTotal;
            Console.WriteLine(
                $"{cartItem.Item.Item.ItemName} x{cartItem.Quantity} @ ${cartItem.Item.UnitPrice} = ${itemTotal}"
            );
        }
        Console.WriteLine($"\nSubtotal: ${totalItemsPrice}");
        if (_discountPercent > 0)
        {
            var discountValue = totalItemsPrice * _discountPercent;
            totalItemsPrice -= discountValue;
            Console.WriteLine($"Discount ({_discountPercent * 100}%): -${discountValue}");
        }

        Console.WriteLine($"Shipping Carrier: {_shippingCarrier}");
        Console.WriteLine($"Shipping Address: {_shippingAddress}");
        Console.WriteLine($"Shipping Cost: ${_shippingCost}");

        var totalBeforeVat = totalItemsPrice + _shippingCost;
        Console.WriteLine($"Total Before VAT: ${totalBeforeVat}");

        var vatRate = 0.21m;
        var vatAmount = totalBeforeVat * vatRate;
        var totalAfterVat = totalBeforeVat + vatAmount;
        Console.WriteLine($"VAT ({vatRate * 100}%): ${vatAmount}");
        Console.WriteLine($"Total After VAT: ${totalAfterVat}");
        Console.WriteLine(paymentMethod);

        Console.WriteLine("\nPress [Enter] to CONFIRM purchase or any other key to CANCEL.");
        var confirmKey = Console.ReadKey(true).Key;
        if (confirmKey == ConsoleKey.Enter)
        {
            Console.WriteLine("\nPurchase Confirmed!");
            ShowFinalConfirmation();
            _discountPercent = 0m;
            _shippingCarrier = null;
            _shippingAddress = null;
            _shippingCost = 0m;

            Console.WriteLine("Thank you for your purchase!");
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey(true);
            foreach (var i in cartItems)
            {
                i.Item.UnitStock -= workQuants.Where(x => x.Key.Item.Id == i.Item.Id).Single().Value;
            }
            ctx.Items.UpdateRange(cartItems.Select(x => x.Item));
            await ctx.SaveChangesAsync();
            _client.ShoppingCart.Clear();
        }
        else
        {
            Console.WriteLine("\nPurchase canceled.");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey(true);
        }
    }
    private void ShowFinalConfirmation()
    {
        Console.WriteLine("=== FINAL CONFIRMATION ===");
        Console.WriteLine("Items were purchased successfully!");
    }
    public override async Task RunMainMenuAsync(IEnumerable<ItemHeader> displayItems)
    {
        uint count = 0;
        List<DisplayHeaders> header = new();
        foreach (var item in displayItems)
        {
            header.Add(new DisplayHeaders(item));
        }
        ShowMainPage(header.AsEnumerable());
        while (true)
        {
            if (App.adminClient)
                return;

            count++;
            Console.WriteLine();
            Console.WriteLine("Options:");
            if (!_isDetailedMode)
            {
                _itemsDisplayContext.DisplayCurrentPage(false);
                Console.WriteLine("[V] View detailed info of an item");
                Console.WriteLine("[B] Go back to main page");
                Console.WriteLine("[G] To Sort");
            }
            else
            {
                Console.WriteLine("[B] Go back to main page");
                Console.WriteLine("[A] Add item to cart");
                Console.WriteLine("[C] Show Cart");
                Console.WriteLine("[S] To Sign In");
                Console.WriteLine("[Y] To Sell Item");
                Console.WriteLine("[J] To Word Search");
            }
            if (_client.User is null)
            {
                Console.WriteLine("[K] To Register");
            }
            if (_client.IsSignedIn)
            {
                Console.WriteLine("[H] Change Profile Information");
            }
            Console.WriteLine("[Q] Quit");

            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.V:
                    if (!_isDetailedMode)
                    {
                        Console.Write("Enter item index to view details: ");
                        var input = Console.ReadLine();
                        if (int.TryParse(input, out int index))
                        {
                            _selectedItemIndex = index;
                            ShowDetailPage(index);
                        }
                        else
                        {
                            Console.WriteLine("Invalid index.");
                        }
                    }
                    break;
                case ConsoleKey.B:
                    if (_isDetailedMode)
                    {
                        _isDetailedMode = false;
                        _selectedItemIndex = -1;
                        ShowMainPage(header);
                    }
                    break;
                case ConsoleKey.A:
                    if (_isDetailedMode && _selectedItemIndex >= 0)
                    {
                        await HandleAddToCartAsync(_selectedItemIndex);
                    }
                    break;
                case ConsoleKey.Q:
                    Console.WriteLine("Exiting...");
                    return;
                case ConsoleKey.C:
                    await ShowCartMenu();
                    break;
                case ConsoleKey.S:
                    await HandleSignInAsync();
                    break;
                case ConsoleKey.H:
                    await ChangeProfileInfoAsync();
                    break;
                case ConsoleKey.Y:
                    await SellItem();
                    break;
                case ConsoleKey.K:
                    await RegisterUser();
                    break;
                case ConsoleKey.G:
                    var dCtx = await Sort();
                    if (dCtx != null)
                        _itemsDisplayContext = dCtx;
                    dCtx.DisplayCurrentPage(false);
                    break;
                case ConsoleKey.J:
                    await TextSearch();
                    break;
            }
        }
    }

    private async Task TextSearch()
    {
        Console.WriteLine("----------------------------------");
        Console.ReadLine();
        var search = CreationHelpers.InputForFieldNClr("Insert Text");
        var casein = "SQL_Latin1_General_CP1_CI_AS";
        search = search.Replace("%", "").Replace("_", "").Trim();
        search = $"%{search}%";
        var ctx = new ItemsDbContext();
        if(search is not null)
        {
            var res = await ctx.ItemHeaders.Where(x =>
            EF.Functions.Like(EF.Functions.Collate(x.PostTitle, casein), search)
            || EF.Functions.Like(EF.Functions.Collate(x.Item.ItemName,casein), search)
            || EF.Functions.Like(EF.Functions.Collate(x.Item.ItemSpecificDescription, casein), $"%{search}%"))
                .Distinct()
                .Include(x=> x.Item)
                    .ThenInclude(x=> x.ItemFamily)
                        .ThenInclude(x=> x.ClassAttribute)
                        .ThenInclude(x=> x.GPCClassification)
                .Include(x=> x.Locations)
                .ToListAsync();
            _itemsDisplayContext = new ItemsDisplayContext<ItemHeader>(res.Select(x => new DisplayHeaders(x)));
            Console.Clear();
            _itemsDisplayContext.DisplayCurrentPage(false);
        }
    }

    private async Task<ItemsDisplayContext<ItemHeader>?> Sort()
    {
        const string gpcGroup = "70[0-9][0-9][0-9][0-9][0-9][0-9]";
        var ctx = new ItemsDbContext();
        var classifications = await ctx.GPCClassification.Where(x => EF.Functions.Like(x.GPCID.ToString(), gpcGroup) 
        || EF.Functions.Like(x.GPCID.ToString(), gpcGroup))
            .Include(x=> x.Child)
            .Include(x=> x.Parent)
                .ThenInclude(x=> x.Parent)
                .ToListAsync();
        int index = 0;
        foreach(var item in classifications)
        {
            index++;
            Console.WriteLine($"[{index}]: {item.GPCID}: {item.GPCName}");
        }
        var selected = CreationHelpers.InputForFieldNClr("Select Category");
        int parsedSelected = -1;
        if (selected is null)
            return null;
        if(int.TryParse(selected, out parsedSelected) && parsedSelected > 0 && parsedSelected-1 < index)
        {
            Console.WriteLine("Traversing Children: Loading Elements...");
            var childrenElems = new List<GPCClassifications>();
            childrenElems.AddRange(await ChildElementsAsync(classifications[parsedSelected -1], ctx));
            List<ItemHeader> headers = new();
            foreach (var elem in childrenElems)
            {
                headers.AddRange(await ctx.ItemHeaders.Where(x =>
                x.Item.ItemFamily
                .Select(x => x.ClassAttribute.GPCClassification.GPCID).Contains(elem.GPCID))
                    .Include(x=> x.Item)
                        .ThenInclude(x=> x.ItemFamily)
                        .ThenInclude(x=> x.ClassAttribute)
                        .ThenInclude(x=>x.GPCClassification)
                    .Include(x=> x.Item)
                        .ThenInclude(x=> x.Currencies)
                    .Include(x=> x.RegisteredVATs)
                        .ThenInclude(x=> x.Country)
                    .ToListAsync());
            }
            Console.Clear();
            return new ItemsDisplayContext<ItemHeader>(headers.Select(x => new DisplayHeaders(x)));
        }
        Console.WriteLine("Selected index was out of range or Not a number, returning...");
        Console.ReadKey(true);
        return null;
    }
    private async Task<List<GPCClassifications>?> ChildElementsAsync(GPCClassifications? parent, ItemsDbContext ctx)
    {
        List<GPCClassifications> classifications = new();
        if(parent is not null)
        {
            await ctx.Entry(parent).Collection(x => x.Child).LoadAsync();
            foreach(var child in parent.Child)
            {
                await ctx.Entry(child).Reference(x => x.Child).LoadAsync();
            }
            if(parent.Child is not null && parent.Child.Count > 0)
                foreach(var item in parent.Child)
                {
                    if(item.Child is not null)
                    {
                        classifications.Add(item.Child);
                        var res = await ChildElementsAsync(item.Child, ctx);
                        if (res is not null && res.Count > 0)
                            classifications.AddRange(res);
                    }
                
                }
        }
        return classifications;
    }
    private async Task SellItem()
    {
        var _ctx = new ItemsDbContext();
        if (!_client.IsSignedIn)
        {
            Console.WriteLine("User Has to be Signed In");
            Console.ReadKey(true);
            return;
        }
        var ctx = new ItemsDbContext();
        var user = await _ctx.Users.FindAsync(_client.User.Id);
        if (user is null)
            user = await _ctx.Users.SingleAsync(x => x.UserPhoneNumber == _client.User.UserPhoneNumber);
        var seller = await _ctx.Sellers.Where(x => x.User.Id == user.Id).SingleOrDefaultAsync();
        if (user is null)
        {
            Console.WriteLine("Something Went Very wrong.....");
            Console.Read();
            return;
        }
        if (seller is null)
        {
            _ctx.Sellers.Add(new Seller()
            {
                User = user,
            });
            await _ctx.SaveChangesAsync();
        }
        var sllr = await _ctx.Sellers.Include(x => x.ItemHeaders).SingleAsync(x => x.User.Id == _client.User.Id);
        var created = await PostItem(ctx, sllr);
        if(created is not null)
            _itemsDisplayContext.AddItem(new DisplayHeaders(created));
        try
        {
            if (created is not null)
            {
                var res = await ctx.ItemHeaders.Where(x => x.PostTitle == created.PostTitle && x.Item.ItemName == created.Item.ItemName).SingleAsync();
                if (res is null)
                    throw new ArgumentNullException("Item Creation Failed");
                ctx.Update(sllr);
                await ctx.SaveChangesAsync();
                Console.WriteLine("Item Successfully Posted, Press [Any] to View Item");
                Console.ReadKey(true);
                var posted = new DisplayHeaders(res);
                posted.Display(true);
                Console.WriteLine("Press [Any] to Return To Cart");
                Console.ReadKey(true);
            }
        }
        catch (Exception exc)
        {
            Console.WriteLine("Something Went Wrong...");
            Console.WriteLine($"{exc.Message} \n\n{exc.InnerException}");
            Console.Read();
        }
    }
    private async Task ChangeProfileInfoAsync()
    {
        if (_client is null || !_client.IsSignedIn)
        {
            Console.WriteLine("You're not Signed In.");
            return;
        }
        var ctx = new ItemsDbContext();
        var displayEdit = new DisplayAlterUserInfo(_client.User);
        Console.Clear();
        var userInfo = displayEdit.Display(true);
        Console.WriteLine(userInfo);
        Console.WriteLine("[O] To Delete Account: Seller Accounts will automatically delist all Items");
        var splitinfo = userInfo.Split('\n');
        Console.WriteLine("Enter Field to Edit");
        var input = Console.ReadLine();
        if(input  == "O" || input == "o")
        {
            UserDelete delete = new UserDelete(ctx);
            await delete.DeleteUserAsync(_client.User);
            return;
        }
        int parseResult = -1;
        if (int.TryParse(input, out parseResult)
            && (parseResult < displayEdit.ComplexHeight
                && parseResult > -1))
        {
            Console.WriteLine("Insert new Value");
            var value = Console.ReadLine();
            var alterInfo = new EditUserInfo();
            var fields = splitinfo[parseResult].Split(":");
            var fieldSplit = fields[1].Split(" ");
            alterInfo = (EditUserInfo)(await alterInfo.InitAsync(displayEdit, ctx, new UserDetailDisplayConfig()));
            this._client.User = await alterInfo.AlterFieldAsync(fieldSplit[2], value);
            return;
        }
        Console.WriteLine("Input was Incorrect returning.");
        Console.ReadKey(true);
        return;
    }
    private async Task<ItemHeader> PostItem(ItemsDbContext ctx, Seller seller)
    {
        CreateItemHeader createHeader = new CreateItemHeader(ctx);
        var item = await createHeader.CreateItemheaderAsync(seller);
       return item;
    }
    private void ShowMainPage(IEnumerable<DisplayHeaders> headers)
    {
        Console.Clear();
        _isDetailedMode = false;
        _selectedItemIndex = -1;
        if (_itemsDisplayContext.DisplayItemsCount < 1)
        {
            _itemsDisplayContext.AddItems(headers);
        }
        _itemsDisplayContext.DisplayCurrentPage(false);
    }
    protected override void ShowDetailPage(int index)
    {
        Console.Clear();
        _isDetailedMode = true;
        var singleContext = new ItemsDisplayContext<ItemHeader>();
        var selected = _itemsDisplayContext.GetItem(index);
        if (selected is not null)
        {
            singleContext.AddItem(new DisplayHeaders(selected));
        }
        singleContext.DisplayCurrentPage(true);
    }
    private async Task HandleAddToCartAsync(int index)
    {
        if (!_client.IsSignedIn)
        {
            Console.WriteLine("You must be signed in to add items to cart.");
            await HandleSignInAsync();
            if (!_client.IsSignedIn)
                Console.ReadKey(true);
            return;
        }
        Console.Write("How many do you want to add? ");
        var input = Console.ReadLine();
        if (!int.TryParse(input, out int quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be greater than zero.");
            return;
        }
        var selected = _itemsDisplayContext.GetItem(index);
        if (selected is null || selected.DeListDate < DateTime.Now)
        {
            Console.WriteLine("item doesnt exist");
            return;
        }
        _client.AddItem(selected, quantity);
        Console.WriteLine($"Added {quantity} of '{selected.Item.ItemName}' to the cart.");
    }
    private async Task HandleSignInAsync()
    {
        _client = await _client.SignInAsync();
        if (_client is not null)
        {
            Console.WriteLine("Sign in successful!");
            if(_client is AdminClient<ItemHeader>)
            {
                App.adminClient = true;
            }
            return;
        }
        Console.WriteLine("Login Failed");
    }
    public override async Task<Menu<ItemHeader>> InitAsync(Client client)
    {
        var ctx = new ItemsDbContext();
        var carriers = await ctx.ShippingCarriers.ToListAsync();
        this._itemsDisplayContext = new ItemsDisplayContext<ItemHeader>();
        this._shippingCarriers = carriers;
        this._client = client;
        return this;
    }
    protected override DisplayItem<ItemHeader> ItemFactory(params object[] args)
    {
        return new DisplayHeaders((ItemHeader)args[0]);
    }
}
