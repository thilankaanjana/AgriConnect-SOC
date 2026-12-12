using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json.Linq;

public class ApiData : IAppData
{
    private readonly LocalData fallback = new LocalData();
    private static readonly string[] AllRoles = { "Farmer", "Supplier", "Officer", "Admin" };

    // ----- accounts / login -----
    public AppUser Login(string phone, string password, out string error)
    {
        error = null;
        string normalized = DemoData.NormalizePhone(phone);
        bool anyServiceReachable = false;

        foreach (string role in AllRoles)
        {
            var res = HttpApi.Post(role, "/api/auth/login", new
            {
                contact = normalized,
                password = password
            });

            if (res.StatusCode == 0)
            {
                continue;
            }

            anyServiceReachable = true;

            if (res.IsSuccess && res.Json != null)
            {
                string otp = res.Json["otp"]?.ToString();
                string challengeId = res.Json["challengeId"]?.ToString();

                if (HttpContext.Current != null && HttpContext.Current.Session != null)
                {
                    HttpContext.Current.Session["BackendOtp"] = otp;
                    HttpContext.Current.Session["BackendChallengeId"] = challengeId;
                    HttpContext.Current.Session["BackendLoginRole"] = role;
                }

                return new AppUser
                {
                    Contact = normalized,
                    Role = role,
                    Status = "Active"
                };
            }

            if (res.StatusCode == 403)
            {
                error = res.Message;
                return null;
            }
        }

        if (!anyServiceReachable)
        {
            error = "Unable to connect to backend microservices. Please ensure Farmer, Supplier, Officer, and Admin services are running.";
            return null;
        }

        error = "Invalid mobile number or password.";
        return null;
    }

    public bool CompleteBackendLogin(AppUser pendingUser, string otpCode, out string token, out string error)
    {
        token = null;
        error = null;

        string role = pendingUser.Role;
        string challengeId = null;

        if (HttpContext.Current != null && HttpContext.Current.Session != null)
        {
            challengeId = HttpContext.Current.Session["BackendChallengeId"] as string;
        }

        ApiResult verifyRes;
        if (role == "Admin" && !string.IsNullOrWhiteSpace(challengeId))
        {
            verifyRes = HttpApi.Post("Admin", "/api/auth/verify-otp", new
            {
                challengeId = Guid.Parse(challengeId),
                otp = otpCode
            });
        }
        else
        {
            verifyRes = HttpApi.Post(role, "/api/auth/verify-otp", new
            {
                contact = pendingUser.Contact,
                otp = otpCode
            });
        }

        if (!verifyRes.IsSuccess || verifyRes.Json == null)
        {
            error = verifyRes.Message;
            return false;
        }

        token = verifyRes.Json["accessToken"]?.ToString();
        string userIdText = verifyRes.Json["userId"]?.ToString();
        string nameText = verifyRes.Json["name"]?.ToString();

        if (int.TryParse(userIdText, out int uid))
        {
            pendingUser.Id = uid;
        }
        if (!string.IsNullOrWhiteSpace(nameText))
        {
            pendingUser.Name = nameText;
        }

        string mePath;
        switch (role)
        {
            case "Supplier": mePath = "/api/suppliers/me"; break;
            case "Officer": mePath = "/api/officers/me"; break;
            case "Admin": mePath = "/api/admin/me"; break;
            default: mePath = "/api/farmers/me"; break;
        }

        var meRes = HttpApi.Get(role, mePath, token);
        if (meRes.IsSuccess && meRes.Json != null)
        {
            pendingUser.Name = meRes.Json["name"]?.ToString() ?? pendingUser.Name;
            pendingUser.Email = meRes.Json["email"]?.ToString() ?? pendingUser.Email;
            pendingUser.Contact = meRes.Json["contact"]?.ToString() ?? pendingUser.Contact;
            pendingUser.Address = meRes.Json["address"]?.ToString() ?? pendingUser.Address;
            pendingUser.District = meRes.Json["district"]?.ToString() ?? pendingUser.District;
            pendingUser.Status = meRes.Json["status"]?.ToString() ?? "Active";
        }

        if (HttpContext.Current != null && HttpContext.Current.Session != null)
        {
            HttpContext.Current.Session.Remove("BackendOtp");
            HttpContext.Current.Session.Remove("BackendChallengeId");
            HttpContext.Current.Session.Remove("BackendLoginRole");
        }

        return true;
    }

    public bool EmailExists(string email)
    {
        return false;
    }

    public bool CreateUser(AppUser actor, AppUser user, out string error)
    {
        error = null;
        string normalizedContact = DemoData.NormalizePhone(user.Contact);

        if (actor == null)
        {
            string targetRole = user.Role == "Supplier" ? "Supplier" : "Farmer";
            var res = HttpApi.Post(targetRole, "/api/auth/register", new
            {
                name = user.Name,
                email = user.Email,
                contact = normalizedContact,
                district = user.District,
                address = user.Address,
                password = user.Password
            });

            if (!res.IsSuccess)
            {
                error = res.Message;
                return false;
            }

            user.Status = "Pending";
            try { HttpApi.Post("Admin", "/api/notifications/new-registration", new { role = targetRole, name = user.Name }); } catch { }
            return true;
        }

        if (user.Role == "Officer")
        {
            var res = HttpApi.Post("Officer", "/api/officers", new
            {
                name = user.Name,
                email = user.Email,
                contact = normalizedContact,
                district = user.District,
                password = user.Password
            });

            if (!res.IsSuccess)
            {
                error = res.Message;
                return false;
            }
            return true;
        }

        var adminUserRes = HttpApi.Post("Admin", "/api/admin/users", new
        {
            role = user.Role,
            name = user.Name,
            email = user.Email,
            contact = normalizedContact,
            district = user.District,
            address = user.Address,
            password = user.Password
        });

        if (!adminUserRes.IsSuccess)
        {
            error = adminUserRes.Message;
            return false;
        }
        return true;
    }

    public void SetUserStatus(AppUser actor, int userId, string status)
    {
        var allUsers = GetUsers();
        var target = allUsers.FirstOrDefault(u => u.Id == userId);
        if (target == null) return;

        string path;
        switch (target.Role)
        {
            case "Supplier": path = "/api/suppliers/" + userId + "/status"; break;
            case "Officer": path = "/api/officers/" + userId + "/status"; break;
            default: path = "/api/farmers/" + userId + "/status"; break;
        }

        HttpApi.Patch(target.Role, path, new { status = status });
    }

    public void OnSignedIn(AppUser user)
    {
        fallback.OnSignedIn(user);
    }

    public int CountActiveUsers(string role)
    {
        return GetUsers().Count(u => u.Role == role && u.Status == "Active");
    }

    // ----- reads -----
    public List<AppUser> GetUsers()
    {
        var combined = new List<AppUser>();

        FetchRoleUsers("Farmer", "/api/farmers", combined);
        FetchRoleUsers("Supplier", "/api/suppliers", combined);
        FetchRoleUsers("Officer", "/api/officers", combined);

        if (combined.Count == 0)
        {
            var adminRes = HttpApi.Get("Admin", "/api/admin/users");
            if (adminRes.IsSuccess && adminRes.Json is JArray arr)
            {
                foreach (var item in arr)
                {
                    combined.Add(ParseUser(item, item["role"]?.ToString() ?? "Farmer"));
                }
            }
        }

        return combined;
    }

    private static void FetchRoleUsers(string role, string endpoint, List<AppUser> target)
    {
        var res = HttpApi.Get(role, endpoint);
        if (res.IsSuccess && res.Json is JArray arr)
        {
            foreach (var item in arr)
            {
                target.Add(ParseUser(item, role));
            }
        }
    }

    private static AppUser ParseUser(JToken item, string defaultRole)
    {
        return new AppUser
        {
            Id = item["id"]?.Value<int>() ?? 0,
            Name = item["name"]?.ToString() ?? "",
            Email = item["email"]?.ToString() ?? "",
            Contact = item["contact"]?.ToString() ?? "",
            Address = item["address"]?.ToString() ?? "",
            District = item["district"]?.ToString() ?? "",
            Role = item["role"]?.ToString() ?? defaultRole,
            Status = item["status"]?.ToString() ?? "Active"
        };
    }

    // =====================================================================
    //  DATA (requests, quotations, orders ...)  -  role aware
    //  Each role reads from the service that really owns the data.
    // =====================================================================
    private static AppUser Me() { return Auth.Current; }
    private static string MyRole() { var m = Auth.Current; return m == null ? "" : (m.Role ?? ""); }

    private static JArray FetchArray(string role, string path)
    {
        var res = HttpApi.Get(role, path);
        if (res.IsSuccess && res.Json is JArray arr) return arr;
        return null;
    }

    // ---- tiny JSON helpers (API names are camelCase, tolerant of old names) ----
    private static JToken Pick(JToken x, string[] keys)
    {
        foreach (string k in keys)
        {
            JToken t = x[k];
            if (t != null && t.Type != JTokenType.Null) return t;
        }
        return null;
    }
    private static string S(JToken x, params string[] keys) { JToken t = Pick(x, keys); return t == null ? "" : t.ToString(); }
    private static decimal Dec(JToken x, params string[] keys)
    {
        JToken t = Pick(x, keys); decimal d;
        return t != null && decimal.TryParse(t.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out d) ? d : 0m;
    }
    private static int Int(JToken x, params string[] keys) { return (int)Math.Round(Dec(x, keys)); }
    private static DateTime Dt(JToken x, params string[] keys)
    {
        JToken t = Pick(x, keys); DateTime d;
        return t != null && DateTime.TryParse(t.ToString(), out d) ? d : DateTime.Now;
    }
    private static int RefToId(string refNo)
    {
        int n; string digits = new string((refNo ?? "").Where(char.IsDigit).ToArray());
        return int.TryParse(digits, out n) ? n : 0;
    }

    private static SupplyRequest ParseRequest(JToken x, string defaultFarmer)
    {
        decimal amount = Dec(x, "amount", "quantity");
        string unit = S(x, "unit");
        string qty = S(x, "qty");
        if (amount == 0 && qty.Length > 0)
        {
            string[] parts = qty.Split(' ');
            decimal a;
            if (decimal.TryParse(parts[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out a)) amount = a;
            if (parts.Length > 1 && unit.Length == 0) unit = parts[1];
        }
        if (qty.Length == 0) qty = amount.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " " + unit;
        string farmer = S(x, "farmer", "farmerName");
        string officer = S(x, "assignedOfficer", "officer");
        return new SupplyRequest
        {
            Id = Int(x, "id", "requestId"),
            FarmerId = Int(x, "farmerId"),
            Farmer = farmer.Length > 0 ? farmer : defaultFarmer,
            Item = S(x, "item", "itemName"),
            Amount = amount,
            Unit = unit,
            Qty = qty,
            Location = S(x, "location", "deliveryLocation"),
            District = S(x, "district"),
            Date = S(x, "date", "preferredDate"),
            Created = Dt(x, "created"),
            Status = S(x, "status").Length > 0 ? S(x, "status") : State.Pending,
            AssignedOfficer = officer.Length > 0 ? officer : "Unassigned",
            ReviewNote = S(x, "reviewNote", "note")
        };
    }

    public List<SupplyRequest> GetRequests()
    {
        var list = new List<SupplyRequest>();
        AppUser me = Me();
        string role = MyRole();
        JArray arr = null;
        string defaultFarmer = "";

        if (role == "Farmer") { arr = FetchArray("Farmer", "/api/supply-requests"); defaultFarmer = me.Name; }
        else if (role == "Supplier")
        {
            // suppliers only see requests the officer already approved (or that are already ordered)
            JArray all = FetchArray("Supplier", "/api/quotations/supply-requests");
            if (all != null)
            {
                arr = new JArray();
                foreach (JToken t in all) { string st = S(t, "status"); if (st == State.Approved || st == State.Confirmed) arr.Add(t); }
            }
        }
        else if (role == "Officer") arr = FetchArray("Officer", "/api/verifications/requests");
        else if (role == "Admin") arr = FetchArray("Farmer", "/api/supply-requests/regional");

        if (arr != null)
            foreach (JToken x in arr)
            {
                SupplyRequest r = ParseRequest(x, defaultFarmer);
                // the Officer API already returns only this officer's district; the pages filter on AssignedOfficerId
                if (role == "Officer") { r.AssignedOfficerId = me.Id; r.AssignedOfficer = me.Name; }
                list.Add(r);
            }
        return list;
    }

    public List<SupplyRequest> GetRequestsForSupplier(AppUser supplier)
    {
        return GetRequests().Where(r => r.Status == State.Approved).ToList();
    }

    private static Quotation ParseQuote(JToken x)
    {
        int supplierId = Int(x, "supplierId");
        string supplier = S(x, "supplier", "supplierName");
        return new Quotation
        {
            Id = Int(x, "id", "quotationId"),
            RequestId = Int(x, "requestId"),
            SupplierId = supplierId,
            Supplier = supplier.Length > 0 ? supplier : (supplierId > 0 ? "Supplier #" + supplierId : ""),
            Price = Dec(x, "price", "quotedPrice"),
            Stock = Int(x, "stock", "availableStock"),
            Delivery = S(x, "delivery", "deliveryEstimate"),
            Created = Dt(x, "created"),
            Status = S(x, "status").Length > 0 ? S(x, "status") : State.Pending,
            ReviewNote = S(x, "reviewNote", "note")
        };
    }

    public List<Quotation> GetQuotes()
    {
        var list = new List<Quotation>();
        AppUser me = Me();
        string role = MyRole();

        if (role == "Supplier")
        {
            JArray arr = FetchArray("Supplier", "/api/quotations");
            if (arr != null) foreach (JToken x in arr) { var q = ParseQuote(x); if (q.SupplierId == 0) q.SupplierId = me.Id; if (q.Supplier.Length == 0 || q.Supplier.StartsWith("Supplier #")) q.Supplier = me.Name; list.Add(q); }
        }
        else if (role == "Officer")
        {
            JArray arr = FetchArray("Officer", "/api/verifications/quotations");
            if (arr != null) foreach (JToken x in arr) list.Add(ParseQuote(x));
        }
        else if (role == "Farmer")
        {
            // the farmer asks the Supplier service for the quotations of each of his own requests
            JArray mine = FetchArray("Farmer", "/api/supply-requests");
            if (mine != null)
                foreach (JToken r in mine)
                {
                    int reqId = Int(r, "id", "requestId");
                    JArray qs = FetchArray("Supplier", "/api/quotations/by-request/" + reqId);
                    if (qs == null) continue;
                    var these = new List<Quotation>();
                    foreach (JToken x in qs) { var q = ParseQuote(x); if (q.RequestId == 0) q.RequestId = reqId; these.Add(q); }
                    bool ordered = these.Any(q => q.Status == "Order Confirmed" || q.Status == State.Selected);
                    foreach (var q in these)
                    {
                        if (q.Status == "Order Confirmed") q.Status = State.Selected;
                        else if (ordered && q.Status == State.Approved) q.Status = State.NotSelected;
                        list.Add(q);
                    }
                }
        }
        return list;
    }

    public List<Order> GetOrders()
    {
        var list = new List<Order>();
        AppUser me = Me();
        string role = MyRole();

        if (role == "Farmer" || role == "Admin")
        {
            JArray arr = FetchArray("Farmer", "/api/orders");
            if (arr != null)
                foreach (JToken x in arr)
                    list.Add(new Order
                    {
                        Id = Int(x, "id", "orderId"),
                        QuoteId = Int(x, "quoteId", "quotationId"),
                        RequestId = Int(x, "requestId"),
                        FarmerId = Int(x, "farmerId"),
                        FarmerName = S(x, "farmerName"),
                        SupplierId = Int(x, "supplierId"),
                        Supplier = S(x, "supplier", "supplierName"),
                        Item = S(x, "item"),
                        Qty = S(x, "qty"),
                        Location = S(x, "location"),
                        Price = Dec(x, "price", "totalAmount"),
                        Created = Dt(x, "created"),
                        DeliveryStatus = S(x, "deliveryStatus").Length > 0 ? S(x, "deliveryStatus") : "Processing"
                    });
        }
        else if (role == "Supplier")
        {
            JArray arr = FetchArray("Supplier", "/api/deliveries");
            if (arr != null)
                foreach (JToken x in arr)
                    list.Add(new Order
                    {
                        Id = RefToId(S(x, "refNo")),          // ORD12 -> 12 (the real order id)
                        SupplierId = me.Id,
                        Supplier = me.Name,
                        FarmerName = S(x, "farmerName"),
                        Item = S(x, "itemText"),
                        Location = S(x, "location"),
                        Price = Dec(x, "price"),
                        Created = DateTime.Now,
                        DeliveryStatus = S(x, "deliveryStatus")
                    });
        }
        return list;
    }

    // ---- crops: the Farmer service keeps crops in memory (not in farmer_db yet) -> stay on demo data ----
    public List<Crop> GetCrops()
    {
        var list = new List<Crop>();
        JArray arr = FetchArray("Farmer", "/api/marketplace/all-crops");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new Crop
            {
                Id = Int(x, "id"),
                FarmerId = Int(x, "farmerId"),
                Farmer = S(x, "farmer"),
                Name = S(x, "name"),
                Qty = S(x, "qty"),
                Price = Dec(x, "price"),
                Location = S(x, "location"),
                Contact = S(x, "contact"),
                Photo = S(x, "photo"),
                CategoryValue = S(x, "category"),
                Tag = S(x, "tag"),
                Status = S(x, "status").Length > 0 ? S(x, "status") : "Available"
            });
        return list;
    }

    public List<InventoryItem> GetInventory()
    {
        var list = new List<InventoryItem>();
        JArray arr = FetchArray("Supplier", "/api/inventory");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new InventoryItem
            {
                Id = Int(x, "id", "itemId"),
                SupplierId = Int(x, "supplierId"),
                Item = S(x, "item", "itemName"),
                Qty = Int(x, "qty", "qtyInStock"),
                Unit = S(x, "unit").Length > 0 ? S(x, "unit") : "kg",
                Price = Dec(x, "price", "unitPrice"),
                Supplier = S(x, "supplier"),
                District = S(x, "district"),
                Contact = S(x, "contact")
            });
        return list;
    }

    public List<InventoryItem> GetSupplierStock()
    {
        if (MyRole() == "Supplier") return GetInventory();
        var list = new List<InventoryItem>();
        JArray arr = FetchArray("Supplier", "/api/inventory/supplier-stock");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new InventoryItem
            {
                Id = Int(x, "id"),
                SupplierId = Int(x, "supplierId"),
                Item = S(x, "item"),
                Qty = Int(x, "qty"),
                Unit = S(x, "unit"),
                Price = Dec(x, "price"),
                Supplier = S(x, "supplier"),
                District = S(x, "district"),
                Contact = S(x, "contact")
            });
        return list;
    }

    public List<StockMovement> GetStockMovements(AppUser supplier)
    {
        var list = new List<StockMovement>();
        JArray arr = FetchArray("Supplier", "/api/inventory/stock-history");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new StockMovement
            {
                Id = Int(x, "id"),
                SupplierId = supplier.Id,
                Item = S(x, "item"),
                Unit = S(x, "unit"),
                Change = Int(x, "change"),
                Balance = Int(x, "balance"),
                Note = S(x, "note"),
                Created = Dt(x, "created")
            });
        return list;
    }

    public List<Recommendation> GetRecommendations()
    {
        var list = new List<Recommendation>();
        JArray arr;
        if (MyRole() == "Farmer")
        {
            arr = new JArray();
            JArray mine = FetchArray("Farmer", "/api/supply-requests");
            if (mine != null)
                foreach (JToken r in mine)
                {
                    JArray recs = FetchArray("Officer", "/api/recommendations/by-request/" + Int(r, "id", "requestId"));
                    if (recs != null) foreach (JToken t in recs) arr.Add(t);
                }
        }
        else arr = FetchArray("Officer", "/api/recommendations");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new Recommendation
            {
                Id = Int(x, "id"),
                RequestId = Int(x, "requestId"),
                OfficerId = Int(x, "officerId"),
                Officer = S(x, "officer"),
                Text = S(x, "text"),
                Created = Dt(x, "created")
            });
        return list;
    }

    public List<Guideline> GetGuidelines()
    {
        var list = new List<Guideline>();
        JArray arr = FetchArray("Officer", "/api/guidelines");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new Guideline
            {
                Id = Int(x, "id"),
                Title = S(x, "title"),
                Author = S(x, "author"),
                Date = S(x, "date"),
                Text = S(x, "text")
            });
        return list;
    }

    public List<Review> GetReviews()
    {
        var list = new List<Review>();
        if (MyRole() != "Officer") return list;
        JArray arr = FetchArray("Officer", "/api/compliance/history");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new Review
            {
                Id = Int(x, "id"),
                Type = S(x, "type"),
                Ref = S(x, "ref"),
                TargetId = RefToId(S(x, "ref")),
                OfficerId = Me().Id,
                Officer = Me().Name,
                Decision = S(x, "decision"),
                Note = S(x, "note"),
                Passed = Int(x, "passed"),
                Total = Int(x, "total"),
                Created = Dt(x, "created")
            });
        return list;
    }

    // notifications / activity: no API endpoint exists yet in the services -> demo data
    public List<Notification> GetNotifications(int userId)
    {
        var list = new List<Notification>();
        string role = MyRole();
        if (role.Length == 0) return list;
        JArray arr = FetchArray(role, "/api/notifications?limit=50");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new Notification { Id = Int(x, "id"), UserId = userId, Text = S(x, "text"), Link = S(x, "link"), Created = Dt(x, "created"), Read = Pick(x, new[] { "read" }) != null && (bool)x["read"] });
        return list;
    }

    public int GetUnreadCount(int userId) { return GetNotifications(userId).Count(n => !n.Read); }

    public List<ActivityEntry> GetActivity()
    {
        var list = new List<ActivityEntry>();
        var res = HttpApi.Get("Admin", "/api/admin/activity-log?page=1&pageSize=100");
        if (!res.IsSuccess || res.Json == null) return list;
        JArray arr = res.Json["entries"] as JArray;
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new ActivityEntry { Id = Int(x, "id"), Created = Dt(x, "created"), User = S(x, "user"), Role = S(x, "role"), Action = S(x, "action") });
        return list;
    }

    // one line in the Admin activity log (never breaks the page if it fails)
    private static void NotifyOfficers(string fromRole, string district, string title, string message, string link)
    {
        try { HttpApi.Post("Officer", "/api/notifications/district", new { district = district, title = title, message = message, link = link }); } catch { }
    }

    private static void LogActivity(string action)
    {
        try { HttpApi.Post("Admin", "/api/activity", new { action = action }); } catch { }
    }
    public List<CropOrder> GetCropOrders(AppUser user)
    {
        var list = new List<CropOrder>();
        if (user == null || user.Role != "Farmer") return list;   // Admin transactions: see notes
        JArray arr = FetchArray("Farmer", "/api/crop-orders/my");
        if (arr == null) return list;
        foreach (JToken x in arr)
            list.Add(new CropOrder
            {
                Id = Int(x, "id"), CropId = Int(x, "cropId"), Crop = S(x, "crop"),
                FarmerId = Int(x, "farmerId"), Farmer = S(x, "farmer"),
                BuyerName = S(x, "buyerName"), BuyerPhone = S(x, "buyerPhone"), BuyerAddress = S(x, "buyerAddress"),
                Quantity = S(x, "quantity"), Total = Dec(x, "total"), Note = S(x, "note"),
                Created = Dt(x, "created"), Status = S(x, "status")
            });
        return list;
    }

    // =====================================================================
    //  FARMER
    // =====================================================================
    // Throws an exception with the real API message when the save fails (the page shows it)
    public SupplyRequest SubmitRequest(AppUser farmer, string item, decimal amount, string unit, string location, string district, string preferredDate)
    {
        var res = HttpApi.Post("Farmer", "/api/supply-requests", new
        {
            itemName = item,
            quantity = amount,
            unit = unit,
            deliveryLocation = location,
            district = district,
            preferredDate = preferredDate
        });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
        LogActivity("Submitted supply request for " + item);
        NotifyOfficers("Farmer", district, "New supply request", farmer.Name + " requested " + amount.ToString("0.##") + " " + unit + " of " + item + " in " + district + ".", "~/Officer/Verifications.aspx");

        SupplyRequest r = ParseRequest(res.Json, farmer.Name);
        r.FarmerId = farmer.Id;
        r.Farmer = farmer.Name;
        r.AssignedOfficer = "An officer";
        return r;
    }

    public bool UpdateRequest(AppUser farmer, int requestId, string item, decimal amount, string unit, string location, string district, string preferredDate, out string error)
    {
        error = null;
        var res = HttpApi.Put("Farmer", "/api/supply-requests/" + requestId, new
        {
            itemName = item, quantity = amount, unit = unit,
            deliveryLocation = location, district = district, preferredDate = preferredDate
        });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    public bool DeleteRequest(AppUser farmer, int requestId, out string error)
    {
        error = null;
        var res = HttpApi.Delete("Farmer", "/api/supply-requests/" + requestId);
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    public bool ConfirmOrder(AppUser farmer, int quoteId, out string error)
    {
        error = null;
        Quotation q = GetQuotes().FirstOrDefault(x => x.Id == quoteId);
        if (q == null) { error = "Quotation not found."; return false; }
        var res = HttpApi.Post("Farmer", "/api/orders", new { supplyRequestId = q.RequestId, quotationId = quoteId });
        if (res.IsSuccess) { LogActivity("Confirmed order for quotation " + quoteId); return true; }
        error = res.Message; return false;
    }

    public bool UpdateCropOrder(AppUser farmer, int orderId, string status, out string error)
    {
        error = null;
        var res = HttpApi.Patch("Farmer", "/api/crop-orders/" + orderId + "/status", new { status = status });
        if (res.IsSuccess) { LogActivity(status + " buyer order BUY" + orderId); return true; }
        error = res.Message; return false;
    }

    public void AddCrop(AppUser farmer, Crop crop)
    {
        var res = HttpApi.Post("Farmer", "/api/crops", new { name = crop.Name, qty = crop.Qty, price = crop.Price, tag = crop.Tag ?? "", location = crop.Location, contact = crop.Contact, photo = crop.Photo ?? "", category = crop.CategoryValue ?? "" });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
        LogActivity("Published crop listing: " + crop.Name);
    }

    public void SetCropStatus(AppUser farmer, int cropId, string status)
    {
        string path = "/api/crops/" + cropId + (status == "Sold Out" ? "/sold-out" : "/relist");
        var res = HttpApi.Put("Farmer", path, new { });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
        LogActivity("Marked crop listing " + cropId + " as " + status);
    }

    public void DeleteCrop(AppUser farmer, int cropId)
    {
        var res = HttpApi.Delete("Farmer", "/api/crops/" + cropId);
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
        LogActivity("Deleted crop listing " + cropId);
    }

    public bool UpdateCrop(AppUser farmer, Crop crop, out string error)
    {
        error = null;
        var res = HttpApi.Put("Farmer", "/api/crops/" + crop.Id, new { name = crop.Name, qty = crop.Qty, price = crop.Price, tag = crop.Tag ?? "", location = crop.Location, contact = crop.Contact, photo = crop.Photo ?? "", category = crop.CategoryValue ?? "" });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    // public buyer (no login)
    public bool PlaceCropOrder(CropOrder order, out string error)
    {
        error = null;
        decimal qty = 0;
        string digits = new string((order.Quantity ?? "").TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());
        decimal.TryParse(digits, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out qty);
        var res = HttpApi.Post("Farmer", "/api/crop-orders", new
        {
            cropId = order.CropId, buyerName = order.BuyerName, buyerPhone = order.BuyerPhone,
            quantity = qty, buyerAddress = order.BuyerAddress, note = order.Note 
        });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    // =====================================================================
    //  SUPPLIER
    // =====================================================================
    public bool SubmitQuotation(AppUser supplier, int requestId, decimal price, int stock, string delivery, out string error)
    {
        error = null;
        var res = HttpApi.Post("Supplier", "/api/quotations", new { requestId = requestId, price = price, stock = stock, delivery = delivery });
        if (res.IsSuccess)
        {
            LogActivity("Submitted quotation for request " + requestId);
            NotifyOfficers("Supplier", supplier.District, "New quotation", supplier.Name + " submitted a quotation for REQ" + requestId + ".", "~/Officer/Verifications.aspx");
            return true;
        }
        error = res.Message; return false;
    }

    public bool UpdateQuotation(AppUser supplier, int quoteId, decimal price, int stock, string delivery, out string error)
    {
        error = null;
        var res = HttpApi.Put("Supplier", "/api/quotations/" + quoteId, new { price = price, stock = stock, delivery = delivery });
        if (res.IsSuccess) { LogActivity("Updated quotation for quotation " + quoteId); return true; }
        error = res.Message; return false;
    }

    public bool UpdateDelivery(AppUser supplier, int orderId, string status, out string error)
    {
        error = null;
        JArray arr = FetchArray("Supplier", "/api/deliveries");
        JToken d = null;
        if (arr != null) d = arr.FirstOrDefault(x => RefToId(S(x, "refNo")) == orderId);
        if (d == null) { error = "Delivery record not found for this order."; return false; }
        var res = HttpApi.Patch("Supplier", "/api/deliveries/" + Int(d, "id") + "/status", new { status = status });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    public void AddInventory(AppUser supplier, InventoryItem item)
    {
        var res = HttpApi.Post("Supplier", "/api/inventory", new { item = item.Item, qty = item.Qty, unit = item.Unit, price = item.Price });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    public void UpdateInventory(AppUser supplier, int itemId, int qty, decimal price)
    {
        var res = HttpApi.Put("Supplier", "/api/inventory/" + itemId, new { qty = qty, price = price });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    public void DeleteInventory(AppUser supplier, int itemId)
    {
        var res = HttpApi.Delete("Supplier", "/api/inventory/" + itemId);
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    // =====================================================================
    //  OFFICER
    // =====================================================================
    private static List<int> PassedIds(bool approve, int passed)
    {
        var ids = new List<int>();
        int n = approve ? 3 : Math.Max(0, Math.Min(3, passed));
        for (int i = 1; i <= n; i++) ids.Add(i);
        return ids;
    }

    public bool ReviewRequest(AppUser officer, int requestId, bool approve, string note, int passed, out string error)
    {
        error = null;
        var res = HttpApi.Post("Officer", "/api/verifications/requests/" + requestId + "/decision", new
        {
            decision = approve ? "Approved" : "Rejected",
            passedCheckIds = PassedIds(approve, passed),
            note = note
        });
        if (res.IsSuccess)
        {
            LogActivity((approve ? "Approved" : "Rejected") + " supply request " + requestId);
            if (approve)
            {
                SupplyRequest r = GetRequests().FirstOrDefault(x => x.Id == requestId);
                if (r != null)
                    try { HttpApi.Post("Supplier", "/api/notifications/district", new { district = r.District, title = "New supply request", message = "REQ" + requestId + " (" + r.Item + ", " + r.Qty + ") in " + r.District + " is approved. You can send a quotation.", link = "~/Supplier/SupplyRequests.aspx" }); } catch { }
            }
            return true;
        }
        error = res.Message; return false;
    }

    public bool ReviewQuotation(AppUser officer, int quoteId, bool approve, string note, int passed, out string error)
    {
        error = null;
        var res = HttpApi.Post("Officer", "/api/verifications/quotations/" + quoteId + "/decision", new
        {
            decision = approve ? "Approved" : "Rejected",
            passedCheckIds = PassedIds(approve, passed),
            note = note
        });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    public void AddRecommendation(AppUser officer, int requestId, string text)
    {
        var res = HttpApi.Post("Officer", "/api/recommendations", new { requestId = requestId, text = text });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    public void AddGuideline(AppUser officer, string title, string text)
    {
        var res = HttpApi.Post("Officer", "/api/guidelines", new { title = title, text = text });
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    public bool UpdateGuideline(AppUser officer, int guidelineId, string title, string text, out string error)
    {
        error = null;
        var res = HttpApi.Put("Officer", "/api/guidelines/" + guidelineId, new { title = title, text = text });
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    public bool DeleteGuideline(AppUser officer, int guidelineId, out string error)
    {
        error = null;
        var res = HttpApi.Delete("Officer", "/api/guidelines/" + guidelineId);
        if (res.IsSuccess) return true;
        error = res.Message; return false;
    }

    // =====================================================================
    //  PROFILE
    // =====================================================================
    public bool UpdateProfile(AppUser user, string name, string contact, string address, string district, out string error)
    {
        error = null;
        string path;
        switch (user.Role)
        {
            case "Supplier": path = "/api/suppliers/me"; break;
            case "Officer": path = "/api/officers/me"; break;
            case "Admin": path = "/api/admin/me"; break;
            default: path = "/api/farmers/me"; break;
        }

        var res = HttpApi.Put(user.Role, path, new
        {
            name = name,
            email = user.Email,
            contact = DemoData.NormalizePhone(contact),
            address = address,
            district = district
        });

        if (!res.IsSuccess) { error = res.Message; return false; }

        user.Name = name;
        user.Contact = DemoData.NormalizePhone(contact);
        user.Address = address;
        user.District = district;
        return true;
    }

    public bool ChangePassword(AppUser user, string currentPassword, string newPassword, out string error)
    {
        error = null;
        var res = HttpApi.Post(user.Role, "/api/auth/change-password", new
        {
            currentPassword = currentPassword,
            newPassword = newPassword,
            confirmPassword = newPassword
        });
        if (!res.IsSuccess) { error = res.Message; return false; }
        return true;
    }

    // ----- notifications / demo -----
    public void MarkNotificationsRead(int userId)
    {
        string role = MyRole();
        if (role.Length > 0) HttpApi.Patch(role, "/api/notifications/mark-read", new { });
    }
    public void ResetDemoData() { fallback.ResetDemoData(); }
}
