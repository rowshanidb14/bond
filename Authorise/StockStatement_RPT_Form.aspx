<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="StockStatement_RPT_Form.aspx.cs" Inherits="Report_StockStatement_RPT_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 180px;
        }
        .style3
        {
            width: 115px;
        }
        .style4
        {
            width: 12px;
        }
        .style5
        {
            width: 10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <p align="center" 
                style="font-size: large; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
            Stock Statement</p>
            <p align="center">
                .</p>
            <table class="style1">
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        Material Type</td>
                    <td class="style5">
                        :</td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server">
                            <asp:ListItem>YARN</asp:ListItem>
                            <asp:ListItem>DYES</asp:ListItem>
                            <asp:ListItem>CHEMICALS</asp:ListItem>
                            <asp:ListItem>ACCESSORIES</asp:ListItem>
                            <asp:ListItem>GREY TOWEL</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        From</td>
                    <td class="style5">
                        :</td>
                    <td>
                        <asp:TextBox ID="txtstockfromdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtstockfromdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtstockfromdate">
                        </asp:CalendarExtender>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; TO&nbsp;&nbsp; :&nbsp;&nbsp;
                        <asp:TextBox ID="txtstoktomdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtstoktomdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtstoktomdate">
                        </asp:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        <asp:Button ID="Button3" runat="server" Font-Bold="True" 
                            onclick="Button3_Click" Text="Find Stock Statement" Width="158px" />
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        The searching criteria of Date is based on Bill Entry Date..</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

