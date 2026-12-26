<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SearchConsumption.aspx.cs" Inherits="Authorise_SearchConsumption" %>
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
     <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Export To Excel</asp:LinkButton>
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
                    <td align="center" colspan="5" 
                        style="font-size: medium; font-weight: bold; color: #333300;">
                        Search Consumption</td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="626px">
                            <asp:ListItem Selected="True">Invoice NO</asp:ListItem>
                            <asp:ListItem>DOC / LC</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Bill Entry No</asp:ListItem>
                            <asp:ListItem>Item Name</asp:ListItem>
                            <asp:ListItem>Item Type</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:Label ID="lblno" runat="server" Text="BOND NO"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txtno" runat="server"></asp:TextBox>
                        &nbsp; &nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txtfromdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtfromdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtfromdate">
                        </asp:CalendarExtender>
                        &nbsp;
                        <asp:Label ID="lblto" runat="server" Text="To Date"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txttodate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txttodate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txttodate">
                        </asp:CalendarExtender>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" onclick="Button1_Click" Text="SEARCH" Width="125px" />
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                    </td>
                    <td class="style2">
                    </td>
                    <td align="center" class="style2">
                        &nbsp;</td>
                    <td class="style2">
                    </td>
                    <td class="style2">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="5"> 
                        <div style="width:1050px; height:400px; overflow:scroll">
                        <asp:GridView ID="GridView1" runat="server">
                      
                        </asp:GridView>
                            </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        
                    </td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td colspan="5" align="center">
                        <asp:GridView ID="GridView2" runat="server">
                            <HeaderStyle BackColor="#FFCCFF" />
                          
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>


    </ContentTemplate></asp:UpdatePanel>
   

</asp:Content>

