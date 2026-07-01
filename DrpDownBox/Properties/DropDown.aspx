<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DropDown.aspx.cs" Inherits="DrpDownBox.Properties.DropDown" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList ID="Country" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Country_SelectedIndexChanged">
               
            </asp:DropDownList>
            <asp:DropDownList ID="State" runat="server" AutoPostBack="true" OnSelectedIndexChanged="State_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:DropDownList ID="Cities" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Cities_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:Label ID="SelectedCountryndStateCity" runat="server" Text=""></asp:Label>
            
        </div>
    </form>
</body>
</html>
