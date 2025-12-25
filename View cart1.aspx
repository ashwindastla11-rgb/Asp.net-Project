<%@ Page Title="Your Cart" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="View cart1.aspx.cs" Inherits="project1.View_cart1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* === PAGE CONTAINER === */
        .cart-container {
            width: 90%;
            max-width: 1000px;
            margin: 50px auto;
            background: #fff;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.08);
            padding: 30px 40px;
            font-family: 'Segoe UI', sans-serif;
        }

        h2.cart-title {
            text-align: center;
            color: #333;
            font-weight: 600;
            margin-bottom: 25px;
        }

        /* === GRID STYLING === */
        .table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .table th {
            background-color: #f8f9fa;
            color: #333;
            padding: 12px;
            text-align: center;
            border-bottom: 2px solid #ddd;
        }

        .table td {
            padding: 12px;
            vertical-align: middle;
            text-align: center;
        }

        .table tr:nth-child(even) {
            background-color: #fdfdfd;
        }

        .table-bordered {
            border: 1px solid #ddd;
            border-radius: 8px;
            overflow: hidden;
        }

        /* === IMAGE STYLING === */
        .product-img {
            border-radius: 8px;
            box-shadow: 0 0 6px rgba(0, 0, 0, 0.1);
        }

        /* === TOTAL SECTION === */
        .cart-summary {
            margin-top: 30px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            border-top: 2px solid #eee;
            padding-top: 20px;
        }

        .total-label {
            font-weight: 600;
            font-size: 20px;
            color: #333;
        }

        .total-amount {
            color: #28a745;
            font-weight: bold;
            font-size: 22px;
        }

        /* === BUTTONS === */
        .btn-success {
            background-color: #28a745;
            color: white;
            padding: 10px 20px;
            border-radius: 8px;
            border: none;
            font-weight: 500;
            transition: all 0.3s ease;
        }

        .btn-success:hover {
            background-color: #218838;
        }

        .btn-delete {
            color: #dc3545;
            text-decoration: none;
            font-weight: 600;
        }

        .btn-delete:hover {
            color: #a71d2a;
            text-decoration: underline;
        }

        /* === EMPTY CART === */
        .empty-cart {
            margin-top: 30px;
            text-align: center;
            color: #777;
            font-size: 18px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="cart-container">

        <h2 class="cart-title">🛒 Your Shopping Cart</h2>

        <!-- CART GRID -->
        <asp:GridView 
            ID="GridView1" 
            runat="server" 
            AutoGenerateColumns="False"
            DataKeyNames="Cart_Id"
            OnRowEditing="GridView1_RowEditing"
            OnRowUpdating="GridView1_RowUpdating"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            CssClass="table table-bordered table-striped">

            <Columns>
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <asp:Image 
                            ID="Image1" 
                            runat="server" 
                            Height="90px" 
                            Width="90px"
                            CssClass="product-img"
                            ImageUrl='<%# Eval("Product_image") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="Product_name" HeaderText="Product" ReadOnly="True" />

                <asp:TemplateField HeaderText="Price (₹)">
                    <ItemTemplate>
                        <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Product_price") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox 
                            ID="txtQuantity" 
                            runat="server"
                            Text='<%# Bind("Quantity") %>'
                            AutoPostBack="true"
                            OnTextChanged="txtQuantity_TextChanged"
                            Width="60">
                        </asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Subtotal (₹)">
                    <ItemTemplate>
                        <asp:Label ID="lblSubtotal" runat="server" Text='<%# Eval("Subtotal") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="True" HeaderText="Edit" />

                <asp:TemplateField HeaderText="Remove">
                    <ItemTemplate>
                        <asp:LinkButton 
                            ID="LinkButton1" 
                            runat="server"
                            Text="❌ Delete"
                            CommandArgument='<%# Eval("Cart_Id") %>'
                            OnCommand="LinkButton1_Command"
                            CssClass="btn-delete">
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <!-- TOTAL SECTION -->
        <div class="cart-summary">
            <div class="total-label">Total Amount:</div>
            <asp:Label ID="Label2" runat="server" CssClass="total-amount"></asp:Label>
        </div>

        <!-- CONFIRM BUTTON -->
        <div style="text-align:right; margin-top:30px;">
            <asp:Button 
                ID="Button2" 
                runat="server" 
                Text="Confirm Order ✅" 
                CssClass="btn-success"
                OnClick="Button1_Click" />
        </div>

        <!-- EMPTY CART MESSAGE -->
        <div class="empty-cart">
            <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>
