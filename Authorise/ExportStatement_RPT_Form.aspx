<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExportStatement_RPT_Form.aspx.cs" Inherits="Report_ExportStatement_RPT_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 216px;
        }
        .style3
        {
            width: 102px;
        }
        .style4
        {
            width: 555px;
        }
        .style5
        {
            width: 371px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <p align="center" 
        style="font-size: medium; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
        Export Statement Search Form</p>
            <table class="style1">
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td class="style5">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        Item Type</td>
                    <td class="style5">
                        <asp:DropDownList ID="dropimptype" runat="server">
                            <asp:ListItem>YARN</asp:ListItem>
                            <asp:ListItem>DYES</asp:ListItem>
                            <asp:ListItem>CHEMICAL</asp:ListItem>
                            <asp:ListItem>ACCESSORIES</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        From</td>
                    <td class="style5">
                        <asp:TextBox ID="txtexpfromdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtexpfromdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtexpfromdate">
                        </asp:CalendarExtender>
                        &nbsp; TO&nbsp;
                        <asp:TextBox ID="txtexptomdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtexptomdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtexptomdate">
                        </asp:CalendarExtender>
                    </td>
                    <td>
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
                        Select&nbsp;date bsed on Invoice Date&nbsp;</td>
                    <td>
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
                        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
                            Text="Load Report" />
                    </td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
            <p align="center">
                &nbsp;</p>
         </ContentTemplate></asp:UpdatePanel>
</asp:Content>

