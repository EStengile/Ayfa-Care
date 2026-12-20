using System;
using System.Web.UI;

namespace AyfaCare.Web
{
    public partial class AuthMaster : MasterPage
    {
        protected void Page_PreRender(object sender, EventArgs e)
        {
            Page.Title = string.IsNullOrEmpty(Page.Title) ? "Ayfa Care" : Page.Title + " | Ayfa Care";
        }
    }
}
