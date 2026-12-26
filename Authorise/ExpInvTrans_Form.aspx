<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="ExpInvTrans_Form.aspx.cs" Inherits="Authorise_ExpInvTrans_Form" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
      <style>
         .modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
  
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Search Bill Form</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="600px" Font-Size="Small" RepeatColumns="6">
                            <asp:ListItem Selected="True">INV</asp:ListItem>
                            <asp:ListItem>Buyer</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Waiting for Receive</asp:ListItem>
                            <asp:ListItem>Pending</asp:ListItem>
                            <asp:ListItem>My Store</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblno" runat="server" Text="Bill NO"></asp:Label>
                        &nbsp;
                        <asp:TextBox ID="txtinvno"  runat="server" Font-Names="Century Gothic" Font-Size="Small" Width="260px"></asp:TextBox>
                          <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtendertxtinvno" runat="server" BehaviorID="txtinvno_AutoCompleteExtendertxtinvno" DelimiterCharacters="" ServicePath="" ServiceMethod="Searchinv" MinimumPrefixLength="1"  TargetControlID="txtinvno">
      </ajaxToolkit:AutoCompleteExtender>

                        <asp:TextBox ID="txtrcvuser"  runat="server" Font-Names="Century Gothic" Font-Size="Small" Width="260px"></asp:TextBox>
          <ajaxToolkit:AutoCompleteExtender ID="txtrcvuser_AutoCompleteExtender" runat="server" BehaviorID="txtrcvuser_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="SearchUser" MinimumPrefixLength="1"  TargetControlID="txtrcvuser">
      </ajaxToolkit:AutoCompleteExtender>
                        <asp:TextBox ID="txtno" runat="server" Font-Size="Small"></asp:TextBox>
                        <asp:TextBox ID="txtbuyer" runat="server" Width="180px" Font-Size="Small"></asp:TextBox>
                           <ajaxToolkit:AutoCompleteExtender ID="txtbuyer_AutoCompleteExtender" runat="server" BehaviorID="TextBox1_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="Searcsupplier" MinimumPrefixLength="1"  TargetControlID="txtbuyer">
      </ajaxToolkit:AutoCompleteExtender>
                        &nbsp; &nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small"></asp:TextBox>
                       <ajaxToolkit:CalendarExtender ID="txtgrndate_CalendarExtender" runat="server" BehaviorID="txtfromdate_CalendarExtender" TargetControlID="txtfromdate" />
&nbsp;&nbsp;<asp:Label ID="lblto" runat="server" Text="To Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txttodate" runat="server" Font-Size="Small"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" BehaviorID="txttodate_CalendarExtender" TargetControlID="txttodate" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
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
                        
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="980px">
                            <Columns> 
                                <asp:BoundField DataField="InvNo" HeaderText="InvNo" />
                                <asp:BoundField DataField="InvDate" HeaderText="InvDate" />
                                <asp:BoundField DataField="DocSL" HeaderText="DocSL" />
                                <asp:BoundField DataField="Buyer" HeaderText="Buyer" />
                                <asp:BoundField DataField="Send_By" HeaderText="Send_By" />
                                <asp:BoundField DataField="Received_By" HeaderText="Received_By" />
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption"  ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                                     <asp:CheckBox ID="chksend" AutoPostBack="true" runat="server" OnCheckedChanged="chksend_CheckedChanged"  />
                                    </ItemTemplate>
                                    <ControlStyle BackColor="ActiveCaption" Font-Bold="True" ForeColor="Aqua" />
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView> </div>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>
               <ajaxToolkit:ModalPopupExtender ID="mpe" BackgroundCssClass ="modal" PopupControlID="pnlPopup" TargetControlID="lbldescription"  CancelControlID="btnClose" runat="server">
        </ajaxToolkit:ModalPopupExtender>
        <br />
   <asp:Panel ID="pnlPopup" runat="server" BackColor="White" BorderStyle="Solid" BorderColor="#000099" CssClass="auto-style1" Height="442px" 
                Width="791px" >
    <div id="Headerdiv" style="font-size:medium" class="header">
         <table style="width:100%">
             <tr style="background-color:#2FBDF1">
                 <td align="center" style="color:white" >
                     Bill Details</td>
                 <td align="right">
                     <asp:Button ID="btnclose" runat="server" CssClass="button" Text="X" />
                 </td>
             </tr>
         </table>
    </div>
    <div id="divDetails" class="body"  
           style=" width:786px; height:384px; overflow:scroll" >

   <table style="width:100%">
             <tr>
                 <td> </td>
                 <td> 
                     <asp:Label ID="Label2" runat="server" Text="Type of Bill"></asp:Label>
                 </td>
                 <td><asp:Label ID="lblbilltype" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label8" runat="server" Text="Concern Dept."></asp:Label></td>
                 <td><asp:DropDownList ID="Dropdept" runat="server" Width="180px">
          <asp:ListItem Selected="True">Audit</asp:ListItem>
          <asp:ListItem>Bank</asp:ListItem>
      <asp:ListItem>PTL</asp:ListItem>
      </asp:DropDownList></td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label3" runat="server" Text="Supplier Name"></asp:Label></td>
                 <td> 
                     <asp:Label ID="lblsuppname" runat="server"></asp:Label></td>
                 <td>Ref. SL</td>
                 <td><asp:Label ID="lblsl" runat="server" Text=""></asp:Label></td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label4" runat="server" Text="Value"></asp:Label></td>
                 <td> 
                    <asp:Label ID="lblvalue" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label9" runat="server" Text="Doc No"></asp:Label></td>
                 <td><asp:Label ID="lblgrnno" runat="server"></asp:Label></td>
             </tr>
       <tr>
                 <td class="auto-style1"> </td>
                 <td class="auto-style1"> <asp:Label ID="Label5" runat="server" Text="Invoice Date"></asp:Label></td>
                 <td class="auto-style1"> 
                     <asp:Label ID="lblgrndate" runat="server"></asp:Label></td>
                 <td class="auto-style1">Total Quantity</td>
                 <td class="auto-style1"><asp:Label ID="lbltotqty" runat="server"></asp:Label></td>
             </tr>
             <tr>
                 <td></td>
                 <td><asp:Label ID="Label6" runat="server" Text="Insert Date"></asp:Label>&nbsp;</td>
                 <td >
                     <asp:Label ID="lblinsertdate" runat="server"></asp:Label>&nbsp;</td>
                 <td>Total Value</td>
                 <td><asp:Label ID="lbltotval" runat="server"></asp:Label></td>
             </tr>
       <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label7" runat="server" Text="Insert User"></asp:Label></td>
                 <td> 
                     <asp:Label ID="lblinsertuser" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label13" runat="server" Text="Total Carton"></asp:Label></td>
                 <td><asp:Label ID="lbltotcarton" runat="server"></asp:Label></td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td><asp:Label ID="Label10" runat="server" Text="User Remarks"></asp:Label></td>
                 <td colspan="3">
                     <asp:TextBox ID="txtuserremarks" runat="server" Width="250px"></asp:TextBox></td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
                 <td>
                     &nbsp;</td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
      
             
             <tr>
                 <td>&nbsp;</td>
                 <td>
                     
                 </td>
                 <td><asp:Button ID="btnsenditem" runat="server" Text="Send Again" Height="31px" Width="100px" OnClick="btnsenditem_Click" Font-Bold="True" />
                     </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
         </table>
        <asp:GridView ID="GridbillsendView" runat="server" Width="754px" Font-Size="Small" AutoGenerateColumns="False">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
            <Columns>
                <asp:BoundField DataField="RcvSL" HeaderText="RSL" />
                <asp:BoundField DataField="Send_By" HeaderText="Send_By" />
                <asp:BoundField DataField="Sending_Date" HeaderText="Sending_Date" />
                <asp:BoundField DataField="Send_Remarks" HeaderText="Send_Remarks" />
                <asp:BoundField DataField="Received_By" HeaderText="Received_By" />
                <asp:BoundField DataField="Received_Date" HeaderText="Received_Date" />
                <asp:BoundField DataField="Rcv_Remarks" HeaderText="Rcv_Remarks" />
                <asp:BoundField DataField="Concern_Dept" HeaderText="Concern_Dept" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lkbtntempdelete" runat="server" OnClick="lkbtntempdelete_Click">Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <br />
        <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
        

    </div>
    <div class="footer" align="center" >
        
    </div>
   </asp:Panel>

    </ContentTemplate></asp:UpdatePanel>
 
   
    
    <asp:LinkButton ID="LinkButton5" runat="server" Font-Bold="True" 
                            onclick="LinkButton5_Click">Export To Excel</asp:LinkButton>
</asp:Content>

