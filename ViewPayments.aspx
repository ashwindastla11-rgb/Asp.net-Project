<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ViewPayments.aspx.cs" Inherits="project1.ViewPayments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridstyle {
            width: 80%;
            margin: auto;
            border: 1px solid #ccc;
        }
        .header {
            background-color: #222;
            color: white;
            font-weight: bold;
        }
        .editbox {
            width: 120px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2 style="text-align:center; margin-top:20px;">Payment Details</h2>

    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
        CssClass="gridstyle" 
        DataKeyNames="OrderID"
        OnRowEditing="GridView1_RowEditing"
        OnRowUpdating="GridView1_RowUpdating"
        OnRowCancelingEdit="GridView1_RowCancelingEdit">

        <Columns>

            <asp:BoundField DataField="OrderID" HeaderText="Order ID" ReadOnly="True" />

            <asp:BoundField DataField="User_Name" HeaderText="Customer Name" />

            <asp:BoundField DataField="Amount" HeaderText="Amount" />

            <asp:TemplateField HeaderText="Order Status">
                <ItemTemplate>
                    <%# Eval("OrderStatus") %>
                </ItemTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="Txt_Status" runat="server" 
                        CssClass="editbox"
                        Text='<%# Eval("OrderStatus") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="true" />

        </Columns>

        <HeaderStyle CssClass="header" />

    </asp:GridView>

</asp:Content>
