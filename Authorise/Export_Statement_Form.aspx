<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Export_Statement_Form.aspx.cs" Inherits="Authorise_Export_Statement_Form" %>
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
                     <asp:LinkButton ID="LinkButton5" runat="server" 
        onclick="LinkButton5_Click">Export To Excel</asp:LinkButton>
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
      
        <div align="center">
        <table class="style4">
            <tr>
                <td align="center" class="style9" colspan="2" 
                    
                    style="background-color: #4F2700; color: #FFFFFF; font-size: x-large; font-weight: bold;">
                    Export Statement Search Form</td>
            </tr>
            <tr>
                <td align="left" class="style3">
                    &nbsp;</td>
                <td align="left" class="style5">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="left" class="style3">
                    <asp:Label ID="Label4" runat="server" Font-Bold="True" Font-Size="Medium" 
                        Text="Select Item"></asp:Label>
                </td>
                <td align="left" class="style5">
                    <asp:DropDownList ID="Droptype" runat="server">
                        <asp:ListItem>YARN</asp:ListItem>
                        <asp:ListItem>CHEMICALS</asp:ListItem>
                        <asp:ListItem>DYES</asp:ListItem>
                        <asp:ListItem>ACCESSORIES</asp:ListItem>
                        <asp:ListItem>GREY TOWEL</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td align="left" class="style3">
                    <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="Medium" 
                        Text="From Date"></asp:Label>
                </td>
                <td align="left" class="style5">
                    <asp:TextBox ID="txtfromdate" runat="server" Width="100px"></asp:TextBox>
                    <asp:CalendarExtender ID="txtfromdate_CalendarExtender" runat="server" 
                        Enabled="True" TargetControlID="txtfromdate">
                    </asp:CalendarExtender>
                    &nbsp;&nbsp;
                    <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Size="Medium" 
                        Text="To Date"></asp:Label>
                    &nbsp;<asp:TextBox ID="txttodate" runat="server" Width="100px"></asp:TextBox>
                    <asp:CalendarExtender ID="txttodate_CalendarExtender" runat="server" 
                        Enabled="True" TargetControlID="txttodate">
                    </asp:CalendarExtender>
                    &nbsp;<asp:Button ID="btnsearch" runat="server" BackColor="#33CCFF" Font-Bold="True" 
                        Font-Size="Medium" Height="32px" onclick="btnsearch_Click" Text="Search" 
                        Width="84px" />
                </td>
            </tr>
            <tr>
                <td align="left" class="style3">
                    &nbsp;</td>
                <td align="right" class="style5">
                     &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" colspan="2" align="left">
                   
                    <asp:GridView ID="GridView1" runat="server"
                        HeaderStyle-BackColor="Gray" HeaderStyle-ForeColor="White" Width="891px">
                        <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                       
                        <HeaderStyle BackColor="#3399FF" ForeColor="White" />
                        <RowStyle ForeColor="Black" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td class="style9" colspan="2">
                    <asp:Label ID="lbltot" runat="server" Font-Bold="True" Font-Size="Medium"></asp:Label>
                    </td>
            </tr>
        </table>
    </div>

</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

