<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExportForm.aspx.cs" Inherits="Authorise_ExportForm" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
            .modalBackground 
        {
            background-color: Gray;
            filter:alpha(opacity=70);
            opacity:0.7; 
        } 
        .modalPopup 
        {
            border: 3px solid Gray;
        background-color:#ffffff; 
            padding:3px; 
            
            }
        .btn
        {
            background-color: #033280;
            color: White;
            font-size: 12px;
            font-weight: bold;
            padding-left: 5px;
        }
         .modalPopup .header
    {
        background-color: #2FBDF1;
        height: 27px;
        color: White;
        line-height: 30px;
        text-align: center;
        font-weight: bold;
          top: 0px;
          left: 0px;
      }
       .modalPopup .button
    {
        height: 23px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        background-color: Red;
        border: 1px solid #5C5C5C;
    }
    .modalPopup .footer
    {
        padding: 3px;
    }
    #mydiv
    {
        width: 672px;
    }
        .style4
        {
            width: 28px;
        }
        .style5
      {
      }
      .style6
      {
          width: 153px;
      }
      .style7
      {
          width: 144px;
      }
        .style8
      {
          width: 144px;
          height: 21px;
      }
      .style9
      {
          width: 153px;
          height: 21px;
      }
      .style10
      {
          height: 21px;
      }
        .auto-style1 {
            height: 28px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
       
<table class="style1" style="width: 100%">
    <tr>
        <td align="center" colspan="5" 
            
            
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;">
            Export Info</td>
    </tr>
    <tr>
        <td align="center" colspan="5" ><asp:Label ID="lblinvsl" runat="server"></asp:Label>.</td>
    </tr>
    <tr>
        <td>
            Invoice NO</td>
        <td colspan="4">
            <asp:TextBox ID="txtinvno" runat="server" Width="300px" 
                ontextchanged="txtinvno_TextChanged"></asp:TextBox>
             <asp:AutoCompleteExtender ID="txtinvno_AutoCompleteExtender" runat="server" ServiceMethod="Searchinv" 
                        MinimumPrefixLength="1" EnableCaching="false" CompletionInterval="100"
                            CompletionSetCount="2" DelimiterCharacters="" Enabled="True" ServicePath="" TargetControlID="txtinvno">
                        </asp:AutoCompleteExtender>
        &nbsp;<asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Find" 
                ToolTip="IF the selected invoice is not in selected project then the invoice item will not display in the list." />
            &nbsp;
        </td>
    </tr>
    <tr>
        <td>
            Exp NO</td>
        <td>
            <asp:TextBox ID="TextBox1" runat="server"  ReadOnly="True" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Exp Date</td>
        <td>
            <asp:TextBox ID="TextBox4" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="TextBox4_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="TextBox4">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            EP NO</td>
        <td>
            <asp:TextBox ID="TextBox2" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            EP Date</td>
        <td>
            <asp:TextBox ID="TextBox5" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="TextBox5_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="TextBox5">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            Ship Bill NO</td>
        <td>
            <asp:TextBox ID="TextBox3" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Ship Bill Date</td>
        <td>
            <asp:TextBox ID="TextBox6" runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
            <asp:CalendarExtender ID="TextBox6_CalendarExtender" runat="server" 
                Enabled="True" TargetControlID="TextBox6">
            </asp:CalendarExtender>
        </td>
    </tr>
    <tr>
        <td>
            Agent</td>
        <td>
            <asp:DropDownList ID="DropDownList1" runat="server" Width="300px">
            </asp:DropDownList>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" colspan="5">                 
            
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" HeaderStyle-BackColor="Pink" 
                onrowdatabound="GridView1_RowDataBound">
                <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
            <Columns>
                        <asp:TemplateField>
                        <HeaderTemplate>
                                      <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" 
                oncheckedchanged="chkSelectAll_CheckedChanged" />
                                    </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chb1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                         <asp:TemplateField HeaderText="ItemName">
                                    <ItemTemplate>
                         <asp:Label ID="lbliname" runat="server" Text='<%# Bind("ItemName") %>'></asp:Label>  
             
                                    </ItemTemplate>
                                </asp:TemplateField>
                         <asp:BoundField DataField="UsePercent" HeaderText="Use %" />
                        <asp:BoundField DataField="UsedQty" HeaderText="Use Qty" />
                        <asp:BoundField DataField="WastagePercent" HeaderText="Wast%" />
                        <asp:BoundField DataField="WastageQty" HeaderText="Wast Qty" />
                         <asp:BoundField DataField="TotalUPQty" HeaderText="TotalQty" />
                        <asp:BoundField DataField="TakenQty" HeaderText="TakenQty" />
                        <asp:BoundField DataField="OpeningQty" HeaderText="OpeningQty" />
                        <asp:BoundField DataField="OpeningVal" HeaderText="OpeningVal" />
                        <asp:BoundField DataField="ClosingQty" HeaderText="ClosingQty" />
                        <asp:BoundField DataField="ClosingVal" HeaderText="ClosingVal" />
                        <asp:BoundField DataField="expmetSL" HeaderText="MetSL" />
                         <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:LinkButton ID="LinkBtnStatus" runat="server" Text='<%# Bind("Status") %>' onclick="LinkBtnStatus_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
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
            <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Save" 
                Width="87px" />
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style1">
            </td>
        <td class="auto-style1">
            </td>
        <td class="auto-style1">
            </td>
        <td class="auto-style1">
            </td>
        <td class="auto-style1">
            </td>
    </tr>
    <tr>
        <td>
            &nbsp;</td>
        <td>
            
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td align="center" colspan="5" style="text-align: left">
            <asp:GridView ID="GridView3" runat="server" Width="912px">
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
</table>
            <asp:Label ID="modallabel" runat="server"></asp:Label>
       <asp:ModalPopupExtender ID="ModalPopupExtender1" TargetControlID="modallabel" PopupControlID="PnlModal" BackgroundCssClass="modalBackground" CancelControlID="btnClose" runat="server">
    </asp:ModalPopupExtender>
     

    <asp:Panel ID="PnlModal"  runat="server" Width="677px" CssClass="modalPopup">
      <div class="header">
       <asp:Label ID="lblSubject" runat="server" Font-Bold="True" Font-Size="Medium" 
              Text="Add Quantity"></asp:Label>
    </div>
     <div id="LargeImageContainerDiv" style="position:absolute; z-index:2">  
        </div>
    <div id = "mydiv" style="width: 100%; height: 400px; overflow: scroll"  runat="server" align="right">
   
   
    <br />
        <div id="detailsdiv" runat="server" align="left">
            <table class="style1">
                <tr>
                    <td class="style6">
                        Invoice NO</td>
                    <td>
                        <asp:Label ID="lblinvno" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        Item Type</td>
                    <td>
                        <asp:Label ID="Label1" runat="server"></asp:Label>
                        <asp:Label ID="lblselecteditem" runat="server"></asp:Label>
                        &nbsp;<asp:Label ID="lblimpitemsl" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        ItemName</td>
                    <td>
                     <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                          <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="DropDownList2" EventName="SelectedIndexChanged" />
                            </Triggers>
                     <ContentTemplate>
                        <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" AppendDataBoundItems="true"
                            onselectedindexchanged="DropDownList2_SelectedIndexChanged" Width="80%">
                            <asp:ListItem>-- pick one --</asp:ListItem>
                        </asp:DropDownList>
                         &nbsp;<asp:Label ID="Label9" runat="server" Font-Size="X-Small"></asp:Label>
                        </ContentTemplate>
                        </asp:UpdatePanel>
                       
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        OpeningQty</td>
                    <td>
                        <asp:Label ID="lblopenqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style9">
                        Opening Value</td>
                    <td class="style10">
                        <asp:Label ID="lblopenvalue" runat="server"></asp:Label>
                    </td>
                    <td class="style10">
                        </td>
                </tr>
                <tr>
                    <td class="style6">
                        Total Quantity</td>
                    <td>
                        <asp:Label ID="lbltotqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        TakenQty</td>
                    <td>
                        <asp:Label ID="lbltakenqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        Necessery Quantity</td>
                    <td>
                        <asp:Label ID="lblnecesseryqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        ClosingQty</td>
                    <td>
                        <asp:Label ID="lblcloseqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        Closing Value</td>
                    <td>
                        <asp:Label ID="lblclosevalue" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        Due Quantity</td>
                    <td>
                        <asp:Label ID="lbldueqty" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        &nbsp;</td>
                    <td>
                        <asp:Button ID="Button4" runat="server" Text="Save" onclick="Button4_Click" 
                            Width="96px" /> <asp:Label ID="lblerrormsg" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="style6">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center" class="style5" colspan="3">
                        <asp:GridView ID="GridView2" runat="server">
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td class="style6">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </div>
        <br />
        <br />
    </div>
          <div class="footer" align="right">
        <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="button" 
                  onclick="btnClose_Click" />
        
    </div>
        </asp:Panel> 
         
</ContentTemplate>
        

</asp:UpdatePanel>
</asp:Content>

