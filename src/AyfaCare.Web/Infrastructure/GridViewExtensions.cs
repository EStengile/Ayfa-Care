using System.Web.UI.WebControls;

namespace AyfaCare.Web.Infrastructure
{
    public static class GridViewExtensions
    {
        /// <summary>Binds data and renders a proper &lt;thead&gt;, which DataTables and screen readers need.</summary>
        public static void BindWithHeader(this GridView grid, object data)
        {
            grid.DataSource = data;
            grid.DataBind();
            if (grid.HeaderRow != null) grid.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }
}
