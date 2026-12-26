<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SearchExportForm.aspx.cs" Inherits="Authorise_SearchExportForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            height: 21px;
        }
  
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <table class="style1">
                <tr>
                    <td align="center" colspan="5" 
                        style="font-size: medium; font-weight: bold; color: #333300;">
                        Search Export</td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="533px">
                            <asp:ListItem Selected="True">Invoice NO</asp:ListItem>
                            <asp:ListItem>DOC / LC</asp:ListItem>
                            <asp:ListItem>Buyer</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Export Date</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="5">
                        <asp:Label ID="lblno" runat="server" Text="BOND NO"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txtno" runat="server"></asp:TextBox>
                        &nbsp;
                        <asp:DropDownList ID="Dropsupplier" runat="server" 
                            DataSourceID="SqlDataSource1" DataTextField="BuyerName" 
                            DataValueField="BuyerName">
                        </asp:DropDownList>
                        &nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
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
                        &nbsp;<asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
                            SelectCommand="SELECT [BuyerName] FROM [BuyerInfoTab]"></asp:SqlDataSource>
                    </td>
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
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                               <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                                     <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" 
                oncheckedchanged="CheckBox1_CheckedChanged" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                </Columns>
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
                        &nbsp;</td>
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

