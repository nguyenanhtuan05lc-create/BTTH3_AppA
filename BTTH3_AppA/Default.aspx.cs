using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace BTTH3_AppA
{
    public partial class _Default : Page
    {
        private const string AppBUrl = "https://localhost:44355/Default.aspx";

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string price = txtPrice.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(price))
            {
                lblResult.Text = "Thiếu dữ liệu!";
                lblResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string url = AppBUrl
                + "?name=" + Server.UrlEncode(name)
                + "&price=" + Server.UrlEncode(price);

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Encoding = Encoding.UTF8;

                    string response = client.DownloadString(url);

                    lblResult.Text = response;
                    lblResult.ForeColor = System.Drawing.Color.Blue;
                }
            }
            catch (Exception ex)
            {
                lblResult.Text = "Lỗi gửi sang AppB: " + ex.Message;
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            ServicePointManager.ServerCertificateValidationCallback =
                delegate { return true; };
        }
        protected void timerFeedback_Tick(object sender, EventArgs e)
        {
            try
            {
                string url = AppBUrl + "?action=getFeedback";

                using (WebClient client = new WebClient())
                {
                    client.Encoding = Encoding.UTF8;

                    string feedback = client.DownloadString(url);

                    if (!string.IsNullOrEmpty(feedback))
                    {
                        lblFeedback.Text = "Phản hồi từ AppB: " + feedback;
                        lblFeedback.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch
            {
                // Không cần báo lỗi liên tục vì Timer chạy 2 giây/lần
            }
        }
    }
}