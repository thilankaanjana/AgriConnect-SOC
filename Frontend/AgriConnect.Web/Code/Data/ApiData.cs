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

    public List<SupplyRequest> GetRequests()
    {
        var res = HttpApi.Get("Farmer", "/api/supply-requests");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<SupplyRequest>();
            foreach (var x in arr)
            {
                list.Add(new SupplyRequest
                {
                    Id = x["requestId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    FarmerId = x["farmerId"]?.Value<int>() ?? 0,
                    Farmer = x["farmerName"]?.ToString() ?? x["farmer"]?.ToString() ?? "",
                    Item = x["itemName"]?.ToString() ?? x["item"]?.ToString() ?? "",
                    Amount = x["quantity"]?.Value<decimal>() ?? x["amount"]?.Value<decimal>() ?? 0,
                    Unit = x["unit"]?.ToString() ?? "kg",
                    Qty = (x["quantity"]?.ToString() ?? x["amount"]?.ToString() ?? "0") + " " + (x["unit"]?.ToString() ?? "kg"),
                    Location = x["deliveryLocation"]?.ToString() ?? x["location"]?.ToString() ?? "",
                    District = x["district"]?.ToString() ?? "",
                    Date = x["preferredDate"]?.ToString() ?? x["date"]?.ToString() ?? "",
                    Status = x["status"]?.ToString() ?? State.Pending,
                    ReviewNote = x["reviewNote"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetRequests();
    }

    public List<SupplyRequest> GetRequestsForSupplier(AppUser supplier)
    {
        return GetRequests().Where(r => r.Status == State.Approved).ToList();
    }

    public List<Quotation> GetQuotes()
    {
        var res = HttpApi.Get("Supplier", "/api/quotations");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<Quotation>();
            foreach (var x in arr)
            {
                list.Add(new Quotation
                {
                    Id = x["quotationId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    RequestId = x["requestId"]?.Value<int>() ?? 0,
                    SupplierId = x["supplierId"]?.Value<int>() ?? 0,
                    Supplier = x["supplierName"]?.ToString() ?? x["supplier"]?.ToString() ?? "",
                    Price = x["quotedPrice"]?.Value<decimal>() ?? x["price"]?.Value<decimal>() ?? 0,
                    Stock = (int)(x["availableStock"]?.Value<decimal>() ?? x["stock"]?.Value<decimal>() ?? 0),
                    Delivery = x["deliveryEstimate"]?.ToString() ?? x["delivery"]?.ToString() ?? "",
                    Status = x["status"]?.ToString() ?? State.Pending,
                    ReviewNote = x["reviewNote"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetQuotes();
    }

    public List<Order> GetOrders()
    {
        var res = HttpApi.Get("Farmer", "/api/orders");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<Order>();
            foreach (var x in arr)
            {
                list.Add(new Order
                {
                    Id = x["orderId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    QuoteId = x["quotationId"]?.Value<int>() ?? x["quoteId"]?.Value<int>() ?? 0,
                    RequestId = x["requestId"]?.Value<int>() ?? 0,
                    FarmerId = x["farmerId"]?.Value<int>() ?? 0,
                    FarmerName = x["farmerName"]?.ToString() ?? "",
                    SupplierId = x["supplierId"]?.Value<int>() ?? 0,
                    Supplier = x["supplierName"]?.ToString() ?? x["supplier"]?.ToString() ?? "",
                    Item = x["itemName"]?.ToString() ?? x["item"]?.ToString() ?? "",
                    Qty = x["quantity"]?.ToString() ?? x["qty"]?.ToString() ?? "",
                    Location = x["deliveryLocation"]?.ToString() ?? x["location"]?.ToString() ?? "",
                    Price = x["totalAmount"]?.Value<decimal>() ?? x["price"]?.Value<decimal>() ?? 0,
                    DeliveryStatus = x["deliveryStatus"]?.ToString() ?? "Processing"
                });
            }
            return list;
        }
        return fallback.GetOrders();
    }

    public List<Crop> GetCrops()
    {
        var res = HttpApi.Get("Farmer", "/api/crops");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<Crop>();
            foreach (var x in arr)
            {
                list.Add(new Crop
                {
                    Id = x["cropId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    FarmerId = x["farmerId"]?.Value<int>() ?? 0,
                    Farmer = x["farmerName"]?.ToString() ?? x["farmer"]?.ToString() ?? "",
                    Name = x["cropName"]?.ToString() ?? x["name"]?.ToString() ?? "",
                    Qty = x["availableQty"]?.ToString() ?? x["qty"]?.ToString() ?? "",
                    Price = x["unitPrice"]?.Value<decimal>() ?? x["price"]?.Value<decimal>() ?? 0,
                    Location = x["location"]?.ToString() ?? "",
                    Contact = x["contactNo"]?.ToString() ?? x["contact"]?.ToString() ?? "",
                    Tag = x["qualityTag"]?.ToString() ?? x["tag"]?.ToString() ?? "",
                    Status = x["status"]?.ToString() ?? "Available",
                    Photo = x["cropImage"]?.ToString() ?? x["photo"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetCrops();
    }

    public List<InventoryItem> GetInventory()
    {
        var res = HttpApi.Get("Supplier", "/api/inventory");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<InventoryItem>();
            foreach (var x in arr)
            {
                list.Add(new InventoryItem
                {
                    Id = x["itemId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    SupplierId = x["supplierId"]?.Value<int>() ?? 0,
                    Item = x["itemName"]?.ToString() ?? x["item"]?.ToString() ?? "",
                    Qty = (int)(x["qtyInStock"]?.Value<decimal>() ?? x["qty"]?.Value<decimal>() ?? 0),
                    Unit = x["unit"]?.ToString() ?? "kg",
                    Price = x["unitPrice"]?.Value<decimal>() ?? x["price"]?.Value<decimal>() ?? 0,
                    Supplier = x["supplierName"]?.ToString() ?? x["supplier"]?.ToString() ?? "",
                    District = x["district"]?.ToString() ?? "",
                    Contact = x["contactNo"]?.ToString() ?? x["contact"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetInventory();
    }

    public List<Recommendation> GetRecommendations()
    {
        var res = HttpApi.Get("Officer", "/api/recommendations");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<Recommendation>();
            foreach (var x in arr)
            {
                list.Add(new Recommendation
                {
                    Id = x["advisoryId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    RequestId = x["requestId"]?.Value<int>() ?? 0,
                    OfficerId = x["officerId"]?.Value<int>() ?? 0,
                    Officer = x["officerName"]?.ToString() ?? x["officer"]?.ToString() ?? "",
                    Text = x["message"]?.ToString() ?? x["text"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetRecommendations();
    }

    public List<Guideline> GetGuidelines()
    {
        var res = HttpApi.Get("Officer", "/api/guidelines");
        if (res.IsSuccess && res.Json is JArray arr)
        {
            var list = new List<Guideline>();
            foreach (var x in arr)
            {
                list.Add(new Guideline
                {
                    Id = x["advisoryId"]?.Value<int>() ?? x["id"]?.Value<int>() ?? 0,
                    Title = x["topic"]?.ToString() ?? x["title"]?.ToString() ?? "",
                    Author = x["officerName"]?.ToString() ?? x["author"]?.ToString() ?? "",
                    Date = x["publishedDate"]?.ToString() ?? DateTime.Now.ToString("yyyy-MM-dd"),
                    Text = x["message"]?.ToString() ?? x["text"]?.ToString() ?? ""
                });
            }
            return list;
        }
        return fallback.GetGuidelines();
    }

    public List<Review> GetReviews() { return fallback.GetReviews(); }
    public List<Notification> GetNotifications(int userId) { return fallback.GetNotifications(userId); }
    public int GetUnreadCount(int userId) { return fallback.GetUnreadCount(userId); }
    public List<ActivityEntry> GetActivity() { return fallback.GetActivity(); }
    public List<InventoryItem> GetSupplierStock() { return GetInventory(); }
    public List<StockMovement> GetStockMovements(AppUser supplier) { return fallback.GetStockMovements(supplier); }
    public List<CropOrder> GetCropOrders(AppUser user) { return fallback.GetCropOrders(user); }

    // ----- farmer -----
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

        if (res.IsSuccess)
        {
            return new SupplyRequest
            {
                FarmerId = farmer.Id,
                Farmer = farmer.Name,
                Item = item,
                Amount = amount,
                Unit = unit,
                Qty = amount + " " + unit,
                Location = location,
                District = district,
                Date = preferredDate,
                Status = State.Pending
            };
        }
        return fallback.SubmitRequest(farmer, item, amount, unit, location, district, preferredDate);
    }

    public bool UpdateCropOrder(AppUser farmer, int orderId, string status, out string error)
    {
        return fallback.UpdateCropOrder(farmer, orderId, status, out error);
    }

    public bool ConfirmOrder(AppUser farmer, int quoteId, out string error)
    {
        error = null;
        var res = HttpApi.Post("Farmer", "/api/orders", new { quotationId = quoteId });
        if (res.IsSuccess) return true;
        return fallback.ConfirmOrder(farmer, quoteId, out error);
    }

    public void AddCrop(AppUser farmer, Crop crop)
    {
        var res = HttpApi.Post("Farmer", "/api/crops", new
        {
            cropName = crop.Name,
            availableQty = crop.Qty,
            unitPrice = crop.Price,
            location = crop.Location,
            contactNo = crop.Contact,
            qualityTag = crop.Tag,
            cropImage = crop.Photo
        });

        if (!res.IsSuccess)
        {
            fallback.AddCrop(farmer, crop);
        }
    }

    public void SetCropStatus(AppUser farmer, int cropId, string status)
    {
        var res = HttpApi.Patch("Farmer", "/api/crops/" + cropId + "/status", new { status = status });
        if (!res.IsSuccess) fallback.SetCropStatus(farmer, cropId, status);
    }

    public void DeleteCrop(AppUser farmer, int cropId)
    {
        var res = HttpApi.Delete("Farmer", "/api/crops/" + cropId);
        if (!res.IsSuccess) fallback.DeleteCrop(farmer, cropId);
    }

    // ----- buyers -----
    public bool PlaceCropOrder(CropOrder order, out string error)
    {
        return fallback.PlaceCropOrder(order, out error);
    }

    // ----- supplier -----
    public bool SubmitQuotation(AppUser supplier, int requestId, decimal price, int stock, string delivery, out string error)
    {
        error = null;
        var res = HttpApi.Post("Supplier", "/api/quotations", new
        {
            requestId = requestId,
            quotedPrice = price,
            availableStock = stock,
            deliveryEstimate = delivery
        });
        if (res.IsSuccess) return true;
        return fallback.SubmitQuotation(supplier, requestId, price, stock, delivery, out error);
    }

    public bool UpdateDelivery(AppUser supplier, int orderId, string status, out string error)
    {
        error = null;
        var res = HttpApi.Patch("Supplier", "/api/deliveries/" + orderId, new { deliveryStatus = status });
        if (res.IsSuccess) return true;
        return fallback.UpdateDelivery(supplier, orderId, status, out error);
    }

    public void AddInventory(AppUser supplier, InventoryItem item)
    {
        var res = HttpApi.Post("Supplier", "/api/inventory", new
        {
            itemName = item.Item,
            qtyInStock = item.Qty,
            unit = item.Unit,
            unitPrice = item.Price
        });
        if (!res.IsSuccess) fallback.AddInventory(supplier, item);
    }

    public void UpdateInventory(AppUser supplier, int itemId, int qty, decimal price)
    {
        var res = HttpApi.Put("Supplier", "/api/inventory/" + itemId, new
        {
            qtyInStock = qty,
            unitPrice = price
        });
        if (!res.IsSuccess) fallback.UpdateInventory(supplier, itemId, qty, price);
    }

    public void DeleteInventory(AppUser supplier, int itemId)
    {
        var res = HttpApi.Delete("Supplier", "/api/inventory/" + itemId);
        if (!res.IsSuccess) fallback.DeleteInventory(supplier, itemId);
    }

    // ----- officer -----
    public bool ReviewRequest(AppUser officer, int requestId, bool approve, string note, int passed, out string error)
    {
        error = null;
        var res = HttpApi.Post("Officer", "/api/verifications/requests/" + requestId, new
        {
            approved = approve,
            remarks = note,
            checksPassed = passed
        });
        if (res.IsSuccess) return true;
        return fallback.ReviewRequest(officer, requestId, approve, note, passed, out error);
    }

    public bool ReviewQuotation(AppUser officer, int quoteId, bool approve, string note, int passed, out string error)
    {
        error = null;
        var res = HttpApi.Post("Officer", "/api/verifications/quotations/" + quoteId, new
        {
            approved = approve,
            remarks = note,
            checksPassed = passed
        });
        if (res.IsSuccess) return true;
        return fallback.ReviewQuotation(officer, quoteId, approve, note, passed, out error);
    }

    public void AddRecommendation(AppUser officer, int requestId, string text)
    {
        var res = HttpApi.Post("Officer", "/api/recommendations", new { requestId = requestId, message = text });
        if (!res.IsSuccess) fallback.AddRecommendation(officer, requestId, text);
    }

    public void AddGuideline(AppUser officer, string title, string text)
    {
        var res = HttpApi.Post("Officer", "/api/guidelines", new { topic = title, message = text });
        if (!res.IsSuccess) fallback.AddGuideline(officer, title, text);
    }

    // ----- profile -----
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

        if (!res.IsSuccess)
        {
            error = res.Message;
            return false;
        }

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

        if (!res.IsSuccess)
        {
            error = res.Message;
            return false;
        }
        return true;
    }

    // ----- edit / delete -----
    public bool UpdateCrop(AppUser farmer, Crop crop, out string error) { return fallback.UpdateCrop(farmer, crop, out error); }
    public bool UpdateRequest(AppUser farmer, int requestId, string item, decimal amount, string unit, string location, string district, string preferredDate, out string error)
    { return fallback.UpdateRequest(farmer, requestId, item, amount, unit, location, district, preferredDate, out error); }
    public bool DeleteRequest(AppUser farmer, int requestId, out string error) { return fallback.DeleteRequest(farmer, requestId, out error); }
    public bool UpdateQuotation(AppUser supplier, int quoteId, decimal price, int stock, string delivery, out string error)
    { return fallback.UpdateQuotation(supplier, quoteId, price, stock, delivery, out error); }
    public bool UpdateGuideline(AppUser officer, int guidelineId, string title, string text, out string error)
    { return fallback.UpdateGuideline(officer, guidelineId, title, text, out error); }
    public bool DeleteGuideline(AppUser officer, int guidelineId, out string error)
    { return fallback.DeleteGuideline(officer, guidelineId, out error); }

    // ----- notifications / demo -----
    public void MarkNotificationsRead(int userId) { fallback.MarkNotificationsRead(userId); }
    public void ResetDemoData() { fallback.ResetDemoData(); }
}