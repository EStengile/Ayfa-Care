using System;
using AyfaCare.Web.Infrastructure;

namespace AyfaCare.Web
{
    public partial class DefaultPage : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ActiveSection = "home";
        }
    }
}
