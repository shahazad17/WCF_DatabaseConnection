<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DisplayStudents.aspx.cs" Inherits="StudentServiceRef_Database.DisplayStudents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
       <div style="margin:20px;">
            <h2>Search Student by RollNo (WCF Service)</h2>
            
            <asp:Label ID="lblRollNo" runat="server" Text="Enter RollNo: "></asp:Label>
            <asp:TextBox ID="txtRollNo" runat="server"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
            
            <br /><br />
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true" BorderColor="Black" BorderWidth="1px">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
