using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Legalx24
{
    public class Utility
    {
        static public System.Data.DataTable _GetDataTable24(String _Query)
        {
            SqlDataAdapter adapter = new SqlDataAdapter(_Query, ConfigurationManager.ConnectionStrings["S24"].ConnectionString);
            System.Data.DataTable dt = new System.Data.DataTable();
            adapter.Fill(dt);
            return dt;
        }


        public static DataTable _GetLocation()
        {
            Page page = HttpContext.Current.Handler as Page;
            DataTable _DataTable = new DataTable();
            SqlDataAdapter _DataAdapter;
            _DataAdapter = new SqlDataAdapter("SELECT city_name FROM cities", ConfigurationManager.ConnectionStrings["S24"].ConnectionString);
            _DataAdapter.Fill(_DataTable);
            return _DataTable;
        }
        public static string _GetFormatedURL(String _Val)
        {
            return _Val.Replace(" ", "-");
        }
        public static String _GetMainContentText(String _PageId, Literal _Literal, Literal _LiteralHeader, DataList _DataList)
        {

            StringBuilder _ContentText = new StringBuilder();

            DataTable _DataTable = _GetDataTable24("select * from CMSContent where ID=" + _PageId + " AND SiteName='Legalx24'");
            if (_DataTable != null && _DataTable.Rows.Count > 0)
            {
                Page page = HttpContext.Current.Handler as Page;
                page.Title = Convert.ToString(_DataTable.Rows[0]["PageTitle"])
                 .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                 .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]));
                if (Convert.ToString(ConfigurationManager.AppSettings["SityOnly"]).Equals("0") && ConfigurationManager.AppSettings["Cities"].Contains(Convert.ToString(HttpContext.Current.Session["City"]).ToLower()))
                    page.Title = Convert.ToString(HttpContext.Current.Session["City"]) + " | " +
                    Convert.ToString(_DataTable.Rows[0]["PAGETITLE"])
                    .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                    .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                    .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                    .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]));
                //Add Keywords Meta Tag
                HtmlMeta keywords = new HtmlMeta();
                keywords.HttpEquiv = "keywords";
                keywords.Name = "keywords";
                keywords.Content = Convert.ToString(_DataTable.Rows[0]["metakey"])
                    .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                    .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                    .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                    .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]));
                page.Header.Controls.Add(keywords);

                //Add Description Meta Tag
                HtmlMeta description = new HtmlMeta();
                description.HttpEquiv = "description";
                description.Name = "description";
                description.Content =
                Convert.ToString(_DataTable.Rows[0]["Description"])
                .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]));
                if (Convert.ToString(ConfigurationManager.AppSettings["SityOnly"]).Equals("0") && ConfigurationManager.AppSettings["Cities"].Contains(Convert.ToString(HttpContext.Current.Session["City"]).ToLower()))
                    description.Content = Convert.ToString(HttpContext.Current.Session["City"]) + " | " +
                    Convert.ToString(_DataTable.Rows[0]["Description"])
                    .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                    .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                    .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                    .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"])); ;
                page.Header.Controls.Add(description);
                if (_LiteralHeader != null)
                    _LiteralHeader.Text =
                    Convert.ToString(_DataTable.Rows[0]["PageHeader"])
                    .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                    .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                    .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                    .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"])); 
                
                _Literal.Text = HttpUtility.HtmlDecode(
                    Convert.ToString(_DataTable.Rows[0]["PageContent"])
                    .Replace("%23", "#")
                    .Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                    .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                    .Replace("_#SiteURL#_", Convert.ToString(ConfigurationManager.AppSettings["HostURL"]))
                    .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                    .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]))
                );
            }


            return _ContentText.ToString();
        }
        public static DataTable GetLinkedSites()
        {
            DataTable dt = new DataTable();

            string conStr = ConfigurationManager.ConnectionStrings["S24"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT id, title, siteurl, logiurl
                         FROM LinkSites
                         WHERE active = 1
                         ORDER BY id ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
        public static string GenerateUrlSegment(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            value = value.Trim();

            // Special characters remove
            value = Regex.Replace(value, @"[^a-zA-Z0-9\s-]", "");

            // Multiple spaces -> single space
            value = Regex.Replace(value, @"\s+", " ").Trim();
            // Space -> hyphen
            value = value.Replace(" ", "-");

            // Multiple hyphens -> single hyphen
            value = Regex.Replace(value, @"-+", "-");

            return value;
        }

        public static string _SetPageContents(Literal _PageContent, Literal _PageHeader, DataList _DataList)
        {
            String _LinkTitle = "Legal Services";
            try
            {
                Page page = HttpContext.Current.Handler as Page;
                if (!String.IsNullOrEmpty(Convert.ToString(page.RouteData.Values["WidgetType"])))
                {
                    String[] _Spliter = { "-in-" };
                    string widget = Convert.ToString(page.RouteData.Values["WidgetType"]).ToLower();

                    string servicePart = widget.Split(new string[] { "-in-" }, StringSplitOptions.None)[0];

                    string Val = servicePart + "-in-_#City#_"; _LinkTitle = Convert.ToString(page.RouteData.Values["WidgetType"]).ToLower().Split(_Spliter, StringSplitOptions.None)[0];
                    DataTable _DataTable = _GetDataTable24(String.Format("SELECT * FROM CMSContent WHERE Title='" + Val.Replace("'", "''") + "' AND SiteName='Legalx24'"));

                    if (_DataTable != null && _DataTable.Rows.Count > 0)
                    {
                        string _PageId = Convert.ToString(_DataTable.Rows[0]["ID"]);
                        //Add Page Title
                        page.Title = Convert.ToString(_DataTable.Rows[0]["PageTitle"]).Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"])).Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                            .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"])).Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]));
                        //Add Keywords Meta Tag
                        HtmlMeta keywords = new HtmlMeta();
                        keywords.HttpEquiv = "keywords";
                        keywords.Name = "keywords";
                        keywords.Content = Convert.ToString(_DataTable.Rows[0]["MetaKey"]).Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"])).Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"])).Replace("_#SName#_", Convert.ToString(HttpContext.Current.Session["SiteName"])).Replace("_#Lawyer#_", Convert.ToString(HttpContext.Current.Session["Legalword"])).Replace("_#Lawyers#_", Convert.ToString(HttpContext.Current.Session["Legalwords"]));
                        page.Header.Controls.Add(keywords);

                        //Add Description Meta Tag
                        HtmlMeta description = new HtmlMeta();
                        description.HttpEquiv = "description";
                        description.Name = "description";
                        description.Content = Convert.ToString(_DataTable.Rows[0]["Description"]).Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"])).Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]))
                            .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                            .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]));
                        page.Header.Controls.Add(description);
                        if (_PageHeader != null)
                            _PageHeader.Text = Convert.ToString(_DataTable.Rows[0]["PageHeader"]).Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"]))
                                .Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"]));
                        _PageContent.Text = HttpUtility.HtmlDecode(Convert.ToString(_DataTable.Rows[0]["PageContent"]).Replace("_#City#_", Convert.ToString(HttpContext.Current.Session["City"])).Replace("_#Area#_", Convert.ToString(HttpContext.Current.Session["Area"])))
                            .Replace("_#Legal#_", Convert.ToString(HttpContext.Current.Session["Legal"]))
                            .Replace("_#Laws#_", Convert.ToString(HttpContext.Current.Session["Laws"]))
                        ;
                        if (!String.IsNullOrEmpty(Convert.ToString(_DataTable.Rows[0]["LinkTitle"])))
                            _LinkTitle = Convert.ToString(_DataTable.Rows[0]["LinkTitle"]);


                    }

                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return _LinkTitle.ToUpper();
        }


        public static void _SetLocationsHome(Literal _LiteralColl1, Literal _LiteralColl2, String _Page, String _PageName)
        {
            string host = ConfigurationManager.AppSettings["HostURL"];

            string currentCity = Convert.ToString(HttpContext.Current.Session["City"]);
            string selectedCityId = Convert.ToString(HttpContext.Current.Request.QueryString["cityid"]);

            StringBuilder sb = new StringBuilder();

            string cityId = "";
            string cityName = currentCity;

            if (!string.IsNullOrEmpty(selectedCityId))
            {
                cityId = selectedCityId;

                DataTable cityInfo = _GetDataTable24(
                    "SELECT city_name FROM cities WHERE id=" + cityId);

                if (cityInfo != null && cityInfo.Rows.Count > 0)
                {
                    cityName = Convert.ToString(cityInfo.Rows[0]["city_name"]);

                    HttpContext.Current.Session["City"] = cityName;
                }
            }
            else
            {
                DataTable cityDt = _GetDataTable24(
                    "SELECT id,city_name FROM cities WHERE city_name='" +
                    currentCity.Replace("'", "''") + "' AND Active=1");

                if (cityDt != null && cityDt.Rows.Count > 0)
                {
                    cityId = Convert.ToString(cityDt.Rows[0]["id"]);
                    cityName = Convert.ToString(cityDt.Rows[0]["city_name"]);
                }
            }

            if (!string.IsNullOrEmpty(cityId))
            {
                string citySlug = _GetFormatedURL(cityName);

                DataTable areaDt = _GetDataTable24(
                    "SELECT area_name FROM areas WHERE city_id=" + cityId + " ORDER BY area_name");

                if (areaDt != null && areaDt.Rows.Count > 0)
                {
                    foreach (DataRow areaRow in areaDt.Rows)
                    {
                        string area = Convert.ToString(areaRow["area_name"]).Trim();
                        string areaSlug = _GetFormatedURL(area);

                        string serviceSlug = _Page.Replace(" ", "-") + "-in-" + citySlug + "-" + areaSlug;

                        string url = host.TrimEnd('/') + "/" +
              citySlug + "/" +
              serviceSlug;
                        sb.Append(
                         "<a href='" + url + @"'
                        class='inline-block bg-gray-100 hover:bg-orange-500 hover:text-white px-3 py-1 rounded-full text-xs whitespace-nowrap transition mr-2 mb-2'>"
                         + area +
                         "</a>");
                    }
                }
            }

            _LiteralColl1.Text = sb.ToString();
        }

        public static void _SetCities(Literal litCities)
        {
            string host = ConfigurationManager.AppSettings["HostURL"].TrimEnd('/');

            StringBuilder sb = new StringBuilder();

            string service = "";

            Page page = HttpContext.Current.Handler as Page;

            if (!String.IsNullOrEmpty(Convert.ToString(page.RouteData.Values["WidgetType"])))
            {
                service = Convert.ToString(page.RouteData.Values["WidgetType"]);

                if (service.Contains("-in-"))
                    service = service.Split(new string[] { "-in-" }, StringSplitOptions.None)[0];
            }
            else
            {
                service = "Corporate-Lawyer";
            }

            DataTable dt = _GetDataTable24(
                "SELECT city_name FROM cities WHERE Active=1 ORDER BY city_name");

            foreach (DataRow dr in dt.Rows)
            {
                string city = dr["city_name"].ToString();

                string citySlug = city.Replace(" ", "-");

                string url = host + "/" +
                             citySlug + "/" +
                             service + "-in-" + citySlug;

                sb.Append("<a href='" + url + "' class='inline-block bg-light px-3 py-1 rounded-full text-xs mr-2 mb-2'>");
                sb.Append(city);
                sb.Append("</a>");
            }

            litCities.Text = sb.ToString();
        }

        public static String _GetCityNameCamlecase(String _Val)
        {
            return _Val.Substring(0, 1).ToUpper() + _Val.Substring(1, _Val.Length - 1);
        }
        public static string GenerateSlug(string phrase)
        {
            if (string.IsNullOrEmpty(phrase)) return "";
            string str = phrase.ToLower();
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = Regex.Replace(str, @"\s+", " ").Trim();
            str = str.Replace(" ", "-");
            str = Regex.Replace(str, @"-+", "-");
            return str;
        }


    }
}