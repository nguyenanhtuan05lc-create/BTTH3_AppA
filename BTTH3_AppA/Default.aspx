<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BTTH3_AppA._Default" Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>AppA - Client Web</title>
</head>
<body>
    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>

                <h2>APP A - CLIENT (WEB)</h2>

                Tên sản phẩm:
                <asp:TextBox ID="txtName" runat="server" />
                <br /><br />

                Giá:
                <asp:TextBox ID="txtPrice" runat="server" />
                <br /><br />

                <asp:Button ID="btnSend" runat="server"
                    Text="Gửi sang AppB"
                    OnClick="btnSend_Click" />

                <br /><br />

                <asp:Label ID="lblResult" runat="server" ForeColor="Blue" />

                <br /><br />

                <asp:Label ID="lblFeedback" runat="server" ForeColor="Green" />

                <asp:Timer ID="timerFeedback" runat="server"
                    Interval="2000"
                    OnTick="timerFeedback_Tick" />

            </ContentTemplate>
        </asp:UpdatePanel>

    </form>
</body>
</html>