<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="LCInfoSearch_Form.aspx.cs" Inherits="Authorise_LCInfoSearch_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <table width="100%">
                <tr>
                    <td align="center" colspan="5" 
                        style="font-size: medium; font-weight: bold; color: #333300;" bgcolor="#FFCCFF">
                        Search LC Info Form</td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="688px">
                            <asp:ListItem Selected="True">LCNO</asp:ListItem>
                            <asp:ListItem>LC Date</asp:ListItem>
                            <asp:ListItem>Supplier</asp:ListItem>
                            <asp:ListItem>Expiry Date</asp:ListItem>
                            <asp:ListItem>Bank Name</asp:ListItem>
                            <asp:ListItem>Entry Date</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:Label ID="lblno" runat="server" Text="LC NO"></asp:Label>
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
                    <td align="center" colspan="5">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" />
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
                    <td class="auto-style1">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="5"><div runat="server" 
                            style="overflow:scroll; height: 400px; width:1050px">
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

