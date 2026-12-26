<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ImportStatement_RPT_Form.aspx.cs" Inherits="Report_ImportStatement_RPT_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 78px;
        }
        .style3
        {
            width: 171px;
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
                Import Statement Search Form</p>

            <table class="style1">
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        Select Statement Type</td>
                    <td colspan="2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" 
                            RepeatDirection="Horizontal" Width="370px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                            <asp:ListItem Selected="True">Import</asp:ListItem>
                            <asp:ListItem>Consumption (Shipping Bill)</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        Item Type</td>
                    <td>
                        <asp:DropDownList ID="dropimptype" runat="server">
                            <asp:ListItem>YARN</asp:ListItem>
                            <asp:ListItem>DYES</asp:ListItem>
                            <asp:ListItem>CHEMICAL</asp:ListItem>
                            <asp:ListItem>ACCESSORIES</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        From Date</td>
                    <td>
                        <asp:TextBox ID="txtimpfromdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtimpfromdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtimpfromdate">
                        </asp:CalendarExtender>
                        &nbsp;&nbsp;&nbsp;&nbsp; TO&nbsp;Date&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtimptomdate" runat="server"></asp:TextBox>
                        <asp:CalendarExtender ID="txtimptomdate_CalendarExtender" runat="server" 
                            Enabled="True" TargetControlID="txtimptomdate">
                        </asp:CalendarExtender>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td>
                        Select&nbsp;date bsed on Bill Entry Date&nbsp;&nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td>
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" 
                            onclick="Button2_Click" Text="Find Import Statement" Width="163px" />
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style2">
                        &nbsp;</td>
                    <td class="style3">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
            <p align="center">
            </p>

        </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>

