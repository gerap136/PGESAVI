using System;

namespace PGESAVI.CapaVistas
{
    public partial class Test : System.Web.UI.Page
    {
        protected void btnTest_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Button clicked on server side.";
        }
    }
}