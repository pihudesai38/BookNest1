
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.Design;
namespace BookNest
{
    public partial class admindashboard : System.Web.UI.Page
    {
        private ReportDocument cr = new ReportDocument();
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string cs = System.Configuration.ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from [Table]", con);
                DataSet ds = new DataSet();
                da.Fill(ds, "Table");
                ds.WriteXml(Server.MapPath("~/TableData.xml"), XmlWriteMode.WriteSchema);
            }
            if (Session["admin"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Label1.Text = "Welcome, BookNest Admin";
            }
        }
        protected void btnTableReport_Click(object sender, EventArgs e)
        {
            string cs = System.Configuration.ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from [Table]", con);
                DataSet ds = new DataSet();
                da.Fill(ds);

                string path = Server.MapPath("~/TableReport.rpt");
                cr.Load(path);
                cr.SetDataSource(ds.Tables[0]);
                cr.Refresh();
                cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Table_Report");
            }
        }
    }

}
