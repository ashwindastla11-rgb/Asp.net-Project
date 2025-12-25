<%@ Page Title="View Product" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ViewOneproduct.aspx.cs" Inherits="project1.ViewOneproduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .product-container {
            display: flex;
            justify-content: center;
            align-items: flex-start;
            flex-wrap: wrap;
            gap: 2rem;
            padding: 2rem;
            background-color: #f9f9f9;
            border-radius: 12px;
        }

        .product-card {
            background: #fff;
            border: 1px solid #ddd;
            border-radius: 12px;
            padding: 1.5rem;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            text-align: center;
            width: 320px;
            transition: 0.3s;
        }

        .product-card:hover {
            transform: scale(1.02);
            box-shadow: 0 4px 15px rgba(0,0,0,0.15);
        }

        .product-card img {
            width: 100%;
            height: 240px;
            object-fit: cover;
            border-radius: 8px;
        }

        .product-name {
            font-size: 20px;
            font-weight: bold;
            color: #333;
            margin-top: 10px;
        }

        .product-description {
            font-size: 15px;
            color: #666;
            margin: 8px 0 15px 0;
            min-height: 40px;
        }

        .price {
            font-size: 18px;
            color: #007bff;
            font-weight: 600;
        }

        .controls {
            margin-top: 20px;
            text-align: center;
        }

        .controls select {
            padding: 6px 10px;
            border-radius: 5px;
            border: 1px solid #ccc;
        }

        .controls button {
            margin-top: 10px;
            padding: 8px 16px;
            background-color: #007bff;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            transition: background-color 0.3s;
        }

        .controls button:hover {
            background-color: #0056b3;
        }

        .message {
            margin-top: 10px;
            color: green;
            font-weight: 600;
            display: block;
        }

        .nav-buttons {
            margin-top: 30px;
            text-align: center;
        }

        .nav-buttons button {
            margin: 5px;
            padding: 8px 16px;
            border-radius: 5px;
            background-color: #6c757d;
            color: white;
            border: none;
            cursor: pointer;
        }

        .nav-buttons button:hover {
            background-color: #5a6268;
        }

        /* Make it look great on mobile */
        @media (max-width: 768px) {
            .product-card {
                width: 100%;
                max-width: 340px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- ✅ Product Display -->
    <div class="product-container">
        <asp:DataList ID="DataList1" runat="server" RepeatColumns="1" CssClass="product-card">
            <ItemTemplate>
                <img src='<%# ResolveUrl(Convert.ToString(Eval("Product_image"))) %>' alt="Product Image" />
                <div class="product-name"><%# Eval("Product_name") %></div>
                <div class="product-description"><%# Eval("Product_description") %></div>
                <div class="price">₹ <%# Eval("Product_price") %></div>
            </ItemTemplate>
        </asp:DataList>
    </div>

    <!-- ✅ Controls Section -->
    <div class="controls">
        <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true"
            OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
        <br />
        <asp:Label ID="Label9" runat="server" Text="" CssClass="price"></asp:Label>
        <br />
        <asp:Button ID="Button1" runat="server" Text="🛒 Add to Cart" OnClick="Button1_Click" />
        <asp:Label ID="Label10" runat="server" CssClass="message"></asp:Label>
    </div>

    <!-- ✅ Navigation Buttons -->
    <div class="nav-buttons">
        <asp:Button ID="Button2" runat="server" Text="View Cart" PostBackUrl="~/View cart1.aspx" />
        <asp:Button ID="Button3" runat="server" Text="Continue Shopping" PostBackUrl="~/ViewAllproduct.aspx" />
    </div>

</asp:Content>
