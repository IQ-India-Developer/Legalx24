using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Legalx24
{
    public partial class Default :Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    string city = "";
                    string area = "";

                    if (!String.IsNullOrEmpty(Convert.ToString(Page.RouteData.Values["WidgetType"])))
                    {
                        string widget = Convert.ToString(Page.RouteData.Values["WidgetType"]);

                        if (Request.Url.Segments.Length > 1)
                        {
                            city = Utility._GetCityNameCamlecase(
                                Request.Url.Segments[1].Replace("/", ""));
                        }

                        Session["City"] = city;

                        if (widget.Contains("-in-"))
                        {
                            string afterIn = widget.Split(new string[] { "-in-" }, StringSplitOptions.None)[1];

                            string citySlug = city.Replace(" ", "-");

                            if (afterIn.StartsWith(citySlug, StringComparison.OrdinalIgnoreCase))
                            {
                                string remaining = afterIn.Substring(citySlug.Length);

                                if (remaining.StartsWith("-"))
                                {
                                    area = remaining.Substring(1).Replace("-", " ");
                                }
                            }
                        }

                        Session["Area"] = area;
                    }

                    if (Session["City"] == null)
                        Session["City"] = ConfigurationManager.AppSettings["DefaultCity"];

                    if (Session["Area"] == null)
                        Session["Area"] = "";

                    string widgetType = Convert.ToString(Page.RouteData.Values["WidgetType"]);

                    if (String.IsNullOrEmpty(widgetType))
                        Utility._GetMainContentText("792", _LiteralContent, null, null);
                    else
                        Utility._SetPageContents(_LiteralContent, null, null);
                }
                catch
                {
                }
            }

        }
    }
    
}