using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;

namespace ParkWise.Web
{
    public static class UiHelper
    {
        /// <summary>Value format used by &lt;input type="datetime-local"&gt;.</summary>
        public const string LocalFormat = "yyyy-MM-ddTHH:mm";

        public static void Show(Label label, string message, bool success)
        {
            label.Text = HttpUtility.HtmlEncode(message);
            label.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
            label.Visible = true;
        }

        public static bool TryParseLocal(string text, out DateTime value)
        {
            return DateTime.TryParseExact((text ?? "").Trim(), LocalFormat, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out value);
        }

        public static DateTime RoundedHourFromNow(int hoursAhead)
        {
            DateTime t = DateTime.Now.AddHours(hoursAhead);
            return new DateTime(t.Year, t.Month, t.Day, t.Hour, 0, 0);
        }
    }
}
