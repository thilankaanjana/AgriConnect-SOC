using System;
using System.Web;

public static class Auth
{
    public static AppUser Current
    {
        get
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null) return null;
            return HttpContext.Current.Session["User"] as AppUser;
        }
    }

    public static string Token
    {
        get
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null) return null;
            return HttpContext.Current.Session["ApiToken"] as string;
        }
        set
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session["ApiToken"] = value;
            }
        }
    }

    public static void SignIn(AppUser u)
    {
        SignIn(u, Token);
    }

    public static void SignIn(AppUser u, string apiToken)
    {
        HttpContext.Current.Session["User"] = u;
        if (!string.IsNullOrWhiteSpace(apiToken))
        {
            HttpContext.Current.Session["ApiToken"] = apiToken;
        }
        AppData.Current.OnSignedIn(u);
    }

    public static void SignOut()
    {
        if (HttpContext.Current != null && HttpContext.Current.Session != null)
        {
            HttpContext.Current.Session.Abandon();
        }
    }

    public static string HomeUrl(string role)
    {
        switch (role)
        {
            case "Supplier": return "~/Supplier/Dashboard.aspx";
            case "Officer": return "~/Officer/Dashboard.aspx";
            case "Admin": return "~/Admin/Dashboard.aspx";
            default: return "~/Farmer/Dashboard.aspx";
        }
    }

    public static string RoleLabel(object role)
    {
        string r = Convert.ToString(role);
        if (r == "Officer") return "Agriculture Officer";
        if (r == "Admin") return "Administrator";
        return r;
    }
}