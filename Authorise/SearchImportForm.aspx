<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SearchImportForm.aspx.cs" Inherits="Authorise_SearchImportForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
     body
{
    margin: 0;
    padding: 0;
    font-family: Arial;
}
.modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
    background-color: Black;
    filter: alpha(opacity=60);
    opacity: 0.6;
    -moz-opacity: 0.8;
}
.center
{
    z-index: 1000;
    margin: 300px auto;
    padding: 10px;
    width: 130px;
    background-color: White;
    border-radius: 10px;
    filter: alpha(opacity=100);
    opacity: 1;
    -moz-opacity: 1;
}
.center img
{
    height: 128px;
    width: 128px;
}
</style>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="../site photo/loader.gif" />
        </div>
    </div>
</ProgressTemplate>
</asp:UpdateProgress>
     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <table width="100%">
                <tr>
                    <td align="center" 
                        style="font-size: medium; font-weight: bold; color: #333300;" bgcolor="#FFCCFF">
                        Search Invoice</td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="799px">
                            <asp:ListItem Selected="True">BILL ENTRY NO</asp:ListItem>
                            <asp:ListItem>FILE NO</asp:ListItem>
                            <asp:ListItem>Supplier</asp:ListItem>
                            <asp:ListItem>Invoice No</asp:ListItem>
                            <asp:ListItem>Invoice Date</asp:ListItem>
                            <asp:ListItem>Entry Date</asp:ListItem>
                            <asp:ListItem>Item</asp:ListItem>
                            <asp:ListItem>Consumption</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblno" runat="server" Text="BOE NO"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txtno" runat="server"></asp:TextBox>
                        &nbsp;
                        <asp:DropDownList ID="Dropsupplier" runat="server" 
                            DataSourceID="SqlDataSource1" DataTextField="SupplierName" 
                            DataValueField="SupplierName">
                        </asp:DropDownList>
                        &nbsp;&nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtfromdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtfromdate">
                        </asp:CalendarExtender>
&nbsp;&nbsp;<asp:Label ID="lblto" runat="server" Text="To Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txttodate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txttodate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txttodate">
                        </asp:CalendarExtender>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
                            SelectCommand="SELECT [SupplierName] FROM [SupplierInfoTab]">
                        </asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                      <asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" 
                            style="overflow:scroll; height: 361px; width:1000px">
                        <asp:GridView ID="GridView1" runat="server">
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView></div>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>


    </ContentTemplate></asp:UpdatePanel>
 
    <asp:LinkButton ID="LinkButton5" runat="server" Font-Bold="True" 
                            onclick="LinkButton5_Click">Export To Excel</asp:LinkButton>
</asp:Content>

