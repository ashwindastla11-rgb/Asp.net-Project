<%@ Page Title="Admin Registration" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="project1.Admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .admin-container {
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 50px 20px;
            background-color: #f4f6f9;
        }

        .admin-card {
            background: #fff;
            width: 500px;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
            padding: 40px;
        }

        .admin-card h2 {
            text-align: center;
            color: #007bff;
            margin-bottom: 25px;
            font-weight: 600;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;
            font-weight: 600;
            margin-bottom: 6px;
            color: #333;
        }

        .form-group input {
            width: 100%;
            padding: 8px 12px;
            border-radius: 6px;
            border: 1px solid #ccc;
            font-size: 15px;
        }

        .form-group input:focus {
            outline: none;
            border-color: #007bff;
            box-shadow: 0 0 5px rgba(0,123,255,0.4);
        }

        .form-group .error {
            color: red;
            font-size: 13px;
        }

        .btn-register {
            width: 100%;
            background-color: #007bff;
            color: white;
            padding: 10px;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
            font-weight: 600;
            transition: background-color 0.3s ease;
        }

        .btn-register:hover {
            background-color: #0056b3;
        }

        .success-label {
            display: block;
            text-align: center;
            margin-top: 15px;
            font-weight: 600;
            color: green;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="admin-container">
        <div class="admin-card">
            <h2>👤 Admin Registration</h2>

            <div class="form-group">
                <label for="TextBox7">Full Name</label>
                <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox7" CssClass="error"
                    ErrorMessage="Please enter your name"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox8">Email</label>
                <asp:TextBox ID="TextBox8" runat="server"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ControlToValidate="TextBox8" CssClass="error"
                    ErrorMessage="Enter a valid email"
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label for="TextBox9">Phone Number</label>
                <asp:TextBox ID="TextBox9" runat="server"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                    ControlToValidate="TextBox9" CssClass="error"
                    ErrorMessage="Enter a valid phone number"
                    ValidationExpression="^[6-9]\d{9}$"></asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label for="TextBox10">Address</label>
                <asp:TextBox ID="TextBox10" runat="server" TextMode="MultiLine" Rows="2"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox10" CssClass="error"
                    ErrorMessage="Address is required"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox11">Username</label>
                <asp:TextBox ID="TextBox11" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                    ControlToValidate="TextBox11" CssClass="error"
                    ErrorMessage="Username is required"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="TextBox12">Password</label>
                <asp:TextBox ID="TextBox12" runat="server" TextMode="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                    ControlToValidate="TextBox12" CssClass="error"
                    ErrorMessage="Password is required"></asp:RequiredFieldValidator>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Register" CssClass="btn-register" OnClick="Button1_Click" />

            <asp:Label ID="Label1" runat="server" CssClass="success-label"></asp:Label>
        </div>
    </div>

</asp:Content>
