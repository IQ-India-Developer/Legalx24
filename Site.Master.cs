using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Legalx24
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLinkedSites();
            }
            if (Session["City"] == null)
            {
                Session["City"] = ConfigurationManager.AppSettings["DefaultCity"];
            }

            if (Session["Area"] == null)
            {
                Session["Area"] = ConfigurationManager.AppSettings["DefaultArea"];
            }

            try
            {
                GenerateNavigation();
                string host = ConfigurationManager.AppSettings["HostURL"].TrimEnd('/');

                string city = Convert.ToString(Session["City"]);
                string area = Convert.ToString(Session["Area"]);

                string cityUrl = Utility.GenerateUrlSegment(city);

                // City-level links — NO AREA
                lnkConsultation.HRef =
                    $"{host}/{cityUrl}/Contact-Us-in-{cityUrl}";

                lnkCriminal.HRef =
                    $"{host}/{cityUrl}/Criminal-Lawyer-in-{cityUrl}";

                lnkFamily.HRef =
                    $"{host}/{cityUrl}/Family-Lawyer-in-{cityUrl}";

                lnkProperty.HRef =
                    $"{host}/{cityUrl}/Property-Lawyer-in-{cityUrl}";

                lnkCorporate.HRef =
                    $"{host}/{cityUrl}/Corporate-Lawyer-in-{cityUrl}";

                lnkAbout.HRef =
                    $"{host}/{cityUrl}/About-Lawyer-in-{cityUrl}";

                lnkContact.HRef =
                    $"{host}/{cityUrl}/Contact-Us-in-{cityUrl}";

                lnkPractice.HRef =
                    $"{host}/{cityUrl}/Practice-Area-in-{cityUrl}";

                DataTable navDt = Utility._GetDataTable24("Select * from SiteNavigation where Site = 'Legalx24' order by Orderby");
                var servicesInfo = GetservicesChildInfo(navDt); // returns (pageSlugDisplay, pageTitle)
                Utility._SetLocationsHome(_LiteralLocationAll, null, servicesInfo.Item1, servicesInfo.Item2);
                Utility._SetCities(_LiteralLocalityAll);
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + Server.HtmlEncode(ex.Message));
                _LiteralNavDesktop.Text = "";
            }


        }
        private void BindLinkedSites()
        {
            DataTable dt = Utility.GetLinkedSites();

            rptLinkedSites.DataSource = dt;
            rptLinkedSites.DataBind();
        }


        private Tuple<string, string> GetservicesChildInfo(DataTable navDt)
        {
            string defaultSlug =
                "Criminal-Lawyer";

            string defaultTitle =
                "Criminal-Lawyer";

            try
            {
                if (navDt == null || navDt.Rows.Count == 0)
                    return Tuple.Create(defaultSlug, defaultTitle);

                string city = Convert.ToString(
                    HttpContext.Current.Session["City"] ?? ""
                ).Trim();

                if (string.IsNullOrEmpty(city))
                {
                    city = Convert.ToString(
                        ConfigurationManager.AppSettings["DefaultCity"] ?? ""
                    ).Trim();
                }

                string area = Convert.ToString(
                    HttpContext.Current.Session["Area"] ?? ""
                ).Trim();

                string currentPath =
                    HttpContext.Current.Request.Url.AbsolutePath.ToLowerInvariant();

                string ReplaceTokens(string value)
                {
                    return (value ?? "")
                        .Replace("_#City#_", city)
                        .Replace("_#Area#_", area);

                }

                DataRow[] GetChildren(string parentId)
                {
                    if (string.IsNullOrWhiteSpace(parentId))
                        return new DataRow[0];

                    if (int.TryParse(parentId, out int numericId))
                        return navDt.Select("ParentID = " + numericId);

                    return navDt.Select(
                        "ParentID = '" + parentId.Replace("'", "''") + "'"
                    );
                }

                // Find Services parent.
                DataRow servicesParent = null;

                DataRow[] parents =
                    navDt.Select("ParentID IS NULL OR ParentID = 0");

                foreach (DataRow parent in parents)
                {
                    string parentTitle = ReplaceTokens(
                        Convert.ToString(parent["Title"] ?? "")
                    );

                    string parentUrl = Convert.ToString(
                        parent["Navurl"] ?? ""
                    );

                    if (parentTitle.IndexOf(
                            "Services",
                            StringComparison.OrdinalIgnoreCase) >= 0 ||
                        parentUrl.IndexOf(
                            "Services",
                            StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        servicesParent = parent;
                        break;
                    }
                }

                if (servicesParent == null)
                    return Tuple.Create(defaultSlug, defaultTitle);

                // Get categories and their service records.
                List<DataRow> serviceRows = new List<DataRow>();

                DataRow[] categories = GetChildren(
                    Convert.ToString(servicesParent["ID"])
                );

                foreach (DataRow category in categories)
                {
                    DataRow[] services = GetChildren(
                        Convert.ToString(category["ID"])
                    );

                    if (services.Length > 0)
                    {
                        serviceRows.AddRange(services);
                    }
                    else
                    {
                        // Compatibility with existing two-level menu.
                        serviceRows.Add(category);
                    }
                }

                if (serviceRows.Count == 0)
                    return Tuple.Create(defaultSlug, defaultTitle);

                DataRow selectedService = serviceRows[0];

                foreach (DataRow service in serviceRows)
                {
                    string serviceTitle = ReplaceTokens(
                        Convert.ToString(service["Title"] ?? "")
                    );

                    string serviceSlug =
                        Utility.GenerateSlug(serviceTitle).ToLowerInvariant();

                    if (!string.IsNullOrEmpty(serviceSlug) &&
                        currentPath.Contains(serviceSlug))
                    {
                        selectedService = service;
                        break;
                    }
                }

                string rawTitle = Convert.ToString(
                    selectedService["Title"] ?? ""
                );

                string pageSlugDisplay =
                    Utility.GenerateUrlSegment(ReplaceTokens(rawTitle));

                string pageTitle = ReplaceTokens(rawTitle);

                return Tuple.Create(pageSlugDisplay, pageTitle);
            }
            catch
            {
                return Tuple.Create(defaultSlug, defaultTitle);
            }
        }

        private void GenerateNavigation()
        {
            try
            {
                DataTable dt = Utility._GetDataTable24(
                    "Select * from SiteNavigation where Site = 'Legalx24' order by Orderby"
                );

                if (dt == null || dt.Rows.Count == 0)
                {
                    _LiteralNavDesktop.Text = "";
                    return;
                }

                string host = Convert.ToString(
                    ConfigurationManager.AppSettings["HostURL"] ?? ""
                ).TrimEnd('/');

                string city = Convert.ToString(
                    HttpContext.Current.Session["City"] ?? ""
                ).Trim();

                string area = Convert.ToString(
                    HttpContext.Current.Session["Area"] ?? ""
                ).Trim();

                if (string.IsNullOrEmpty(city))
                {
                    city = Convert.ToString(
                        ConfigurationManager.AppSettings["DefaultCity"] ?? ""
                    ).Trim();
                }

                string citySlug = string.IsNullOrEmpty(city)
                    ? ""
                    : Utility.GenerateUrlSegment(city);


                // Replace dynamic placeholders in menu titles and URLs.
                string ReplaceTokens(string value)
                {
                    return (value ?? "")
                        .Replace("_#City#_", city)
                        .Replace("_#Area#_", area);

                }

                // Get children of any menu item.
                DataRow[] GetChildren(string parentId)
                {
                    if (string.IsNullOrWhiteSpace(parentId))
                        return new DataRow[0];

                    if (int.TryParse(parentId, out int numericId))
                        return dt.Select("ParentID = " + numericId);

                    return dt.Select(
                        "ParentID = '" + parentId.Replace("'", "''") + "'"
                    );
                }

                // Generate the same dynamic URLs as your existing method.
                string BuildUrl(string rawNavUrl, bool includeCity)
                {
                    if (string.IsNullOrWhiteSpace(rawNavUrl))
                        return host;

                    string nav = ReplaceTokens(rawNavUrl).Trim();

                    if (nav.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        nav.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        return nav;
                    }

                    nav = nav.TrimStart('/');
                    nav = Utility.GenerateUrlSegment(nav);

                    if (nav.Equals("Default", StringComparison.OrdinalIgnoreCase) ||
                        nav.Equals("Default.aspx", StringComparison.OrdinalIgnoreCase))
                    {
                        return host;
                    }

                    string url = host;

                    if (includeCity && !string.IsNullOrEmpty(citySlug))
                    {
                        url += "/" + citySlug;
                    }

                    return url + "/" + nav;
                }

                StringBuilder dsktp = new StringBuilder();

                DataRow[] parents = dt.Select("ParentID IS NULL OR ParentID = 0");

                foreach (DataRow row in parents)
                {
                    string idRaw = Convert.ToString(row["ID"] ?? "");
                    string title = ReplaceTokens(
                        Convert.ToString(row["Title"] ?? "")
                    );

                    string parentNav = Convert.ToString(row["Navurl"] ?? "");

                    DataRow[] children = GetChildren(idRaw);

                    bool isServicesParent =
                        title.IndexOf("Services", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        parentNav.IndexOf("Services", StringComparison.OrdinalIgnoreCase) >= 0;

                    // Normal menu item without dropdown.
                    if (children.Length == 0)
                    {
                        string url = BuildUrl(parentNav, true);

                        dsktp.AppendFormat(
                            "<li><a href='{0}'>{1}</a></li>",
                            HttpUtility.HtmlAttributeEncode(url),
                            HttpUtility.HtmlEncode(title)
                        );

                        continue;
                    }

                    // Services parent opens the first available service.
                    string parentDefaultLink = null;

                    if (isServicesParent)
                    {
                        foreach (DataRow category in children)
                        {
                            string categoryId = Convert.ToString(category["ID"] ?? "");
                            DataRow[] services = GetChildren(categoryId);

                            if (services.Length > 0)
                            {
                                parentDefaultLink = BuildUrl(
                                    Convert.ToString(services[0]["Navurl"] ?? ""),
                                    true
                                );
                                break;
                            }

                            // Also support existing two-level records.
                            if (!string.IsNullOrWhiteSpace(
                                Convert.ToString(category["Navurl"] ?? "")))
                            {
                                parentDefaultLink = BuildUrl(
                                    Convert.ToString(category["Navurl"]),
                                    true
                                );
                                break;
                            }
                        }
                    }

                    dsktp.Append("<li class='group inline-block'>");

                    if (!string.IsNullOrEmpty(parentDefaultLink))
                    {
                        dsktp.AppendFormat(
                            "<a href='{0}' class='menu-parent-link'>{1} " +
                            "<i class='fas fa-chevron-down'></i></a>",
                            HttpUtility.HtmlAttributeEncode(parentDefaultLink),
                            HttpUtility.HtmlEncode(title)
                        );
                    }
                    else
                    {
                        dsktp.AppendFormat(
                            "<button type='button' class='menu-parent-link'>" +
                            "{0} <i class='fas fa-chevron-down'></i></button>",
                            HttpUtility.HtmlEncode(title)
                        );
                    }

                    // Mega menu starts here.
                    dsktp.Append("<div class='mega-dropdown'>");
                    dsktp.Append("<div class='mega-dropdown-grid'>");

                    foreach (DataRow category in children)
                    {
                        string categoryId = Convert.ToString(
                            category["ID"] ?? ""
                        );

                        string categoryTitle = ReplaceTokens(
                            Convert.ToString(category["Title"] ?? "")
                        );

                        string categoryNav = Convert.ToString(
                            category["Navurl"] ?? ""
                        );

                        DataRow[] services = GetChildren(categoryId);

                        dsktp.Append("<div class='mega-category'>");

                        // Category heading.
                        if (services.Length == 0 && !string.IsNullOrWhiteSpace(categoryNav))
                        {
                            string categoryUrl = BuildUrl(categoryNav, true);

                            dsktp.AppendFormat(
                                "<h5><a class='mega-category-title-link' href='{0}'>{1}</a></h5>",
                                HttpUtility.HtmlAttributeEncode(categoryUrl),
                                HttpUtility.HtmlEncode(categoryTitle)
                            );
                        }
                        else
                        {
                            dsktp.AppendFormat(
                                "<h5>{0}</h5>",
                                HttpUtility.HtmlEncode(categoryTitle)
                            );
                        }

                        // Individual services under the category.
                        foreach (DataRow service in services)
                        {
                            string serviceTitle = ReplaceTokens(
                                Convert.ToString(service["Title"] ?? "")
                            );

                            string serviceNav = Convert.ToString(
                                service["Navurl"] ?? ""
                            );

                            string serviceUrl = BuildUrl(serviceNav, true);

                            dsktp.AppendFormat(
                                "<a class='mega-service-link' href='{0}'>{1}</a>",
                                HttpUtility.HtmlAttributeEncode(serviceUrl),
                                HttpUtility.HtmlEncode(serviceTitle)
                            );
                        }

                        // If no third-level records exist, preserve old menu behavior.
                        if (services.Length == 0 &&
                            string.IsNullOrWhiteSpace(categoryNav))
                        {
                            dsktp.AppendFormat(
                                "<span class='mega-empty-category'>{0}</span>",
                                HttpUtility.HtmlEncode(categoryTitle)
                            );
                        }

                        dsktp.Append("</div>");
                    }

                    // Talk to a Lawyer column.
                    string consultationUrl = host;

                    if (!string.IsNullOrEmpty(citySlug))
                    {
                        consultationUrl += "/" + citySlug;
                    }

                    consultationUrl += "/Contact-Us-in-" + citySlug;

                    dsktp.Append("<div class='mega-category mega-cta'>");
                    dsktp.Append("<h5>Talk to a Lawyer</h5>");
                    dsktp.Append("<p>Need help to find the right lawyer?</p>");

                    dsktp.AppendFormat(
                        "<a class='mega-start-btn' href='{0}'>Start Here</a>",
                        HttpUtility.HtmlAttributeEncode(consultationUrl)
                    );

                    dsktp.Append("</div>");

                    dsktp.Append("</div>");
                    dsktp.Append("</div>");
                    dsktp.Append("</li>");
                }

                _LiteralNavDesktop.Text = dsktp.ToString();
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + Server.HtmlEncode(ex.Message));
                _LiteralNavDesktop.Text = "";
            }
        }

    }
}