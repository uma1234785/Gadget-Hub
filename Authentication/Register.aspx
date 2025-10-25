<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="GadgetHubClient.Authentication.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register - Gadget Hub</title>
     <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet"/>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            background-color: #6ee3f4;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .container {
            display: flex;
            width: 750px;
            border-radius: 8px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
            overflow: hidden;
        }

        .info-section {
            width: 40%;
            background-color: #2b6cb0;
            color: white;
            padding: 30px;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }

        .info-section h2 {
            font-size: 20px;
            margin-bottom: 15px;
        }

        .info-section p {
            font-size: 14px;
            line-height: 1.6;
        }

        .info-section button {
            margin-top: 20px;
            padding: 10px;
            background-color: white;
            color: #2b6cb0;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-weight: bold;
        }

        .register-section {
            width: 60%;
            background-color: white;
            padding: 40px 30px;
        }

        .register-section h2 {
            text-align: center;
            margin-bottom: 25px;
            color: #2b6cb0;
        }

        label {
            font-weight: bold;
            color: #2b6cb0;
            display: block;
            margin-bottom: 5px;
        }

        input[type="text"],
        input[type="password"],
        input[type="email"],
        select {
            width: 100%;
            padding: 10px;
            margin: 6px 0 16px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
        }

        .register-btn {
            width: 100%;
            background-color: #2b6cb0;
            color: white;
            padding: 12px;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            cursor: pointer;
            margin-top: 10px;
            transition: background-color 0.3s;
        }

        .register-btn:hover {
            background-color: #204e8a;
        }

        .error {
            color: #f44336;
            font-size: 13px;
            margin-top: -10px;
            margin-bottom: 10px;
            display: block;
        }

        .success {
            color: #4CAF50;
            font-size: 14px;
            margin-bottom: 15px;
            text-align: center;
        }

        .login-link {
            text-align: center;
            margin-top: 20px;
            color: #2b6cb0;
        }

        .login-link a {
            color: #2b6cb0;
            font-weight: bold;
            text-decoration: none;
        }

        .login-link a:hover {
            text-decoration: underline;
        }

        .password-container {
            position: relative;
        }

        .toggle-password {
            position: absolute;
            right: 10px;
            top: 35px;
            cursor: pointer;
            user-select: none;
        }
        .success-message {
    color: #4CAF50; /* Green color */
    font-weight: bold;
    padding: 10px;
    margin: 10px 0;
    background-color: #e8f5e9;
    border: 1px solid #a5d6a7;
    border-radius: 4px;
    display: block; /* Ensure it's visible */
}
    </style>
    <script type="text/javascript">
        function togglePasswordVisibility() {
            const passwordField = document.getElementById('<%= txtPassword.ClientID %>');
            const eyeIcon = document.querySelector('.toggle-password i');

            if (passwordField.type === 'password') {
                passwordField.type = 'text';
                eyeIcon.textContent = 'visibility_off';
            } else {
                passwordField.type = 'password';
                eyeIcon.textContent = 'visibility';
            }
        }

        function validateForm() {
            const username = document.getElementById('<%= txtUsername.ClientID %>').value.trim();
            const email = document.getElementById('<%= txtEmail.ClientID %>').value.trim();
            const password = document.getElementById('<%= txtPassword.ClientID %>').value.trim();
            const role = document.getElementById('<%= ddlRole.ClientID %>').value;

            // Clear previous errors
            document.getElementById('<%= lblUsernameError.ClientID %>').style.display = 'none';
            document.getElementById('<%= lblEmailError.ClientID %>').style.display = 'none';
            document.getElementById('<%= lblPasswordError.ClientID %>').style.display = 'none';
            document.getElementById('<%= lblError.ClientID %>').style.display = 'none';

            let isValid = true;

            // Validate username
            if (username === '') {
                document.getElementById('<%= lblUsernameError.ClientID %>').textContent = 'Username is required';
                document.getElementById('<%= lblUsernameError.ClientID %>').style.display = 'block';
                isValid = false;
            } else if (username.length < 4) {
                document.getElementById('<%= lblUsernameError.ClientID %>').textContent = 'Username must be at least 4 characters';
                document.getElementById('<%= lblUsernameError.ClientID %>').style.display = 'block';
                isValid = false;
            }

            // Validate email
            const emailRegex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
            if (email === '') {
                document.getElementById('<%= lblEmailError.ClientID %>').textContent = 'Email is required';
                document.getElementById('<%= lblEmailError.ClientID %>').style.display = 'block';
                isValid = false;
            } else if (!emailRegex.test(email)) {
                document.getElementById('<%= lblEmailError.ClientID %>').textContent = 'Invalid email format';
                document.getElementById('<%= lblEmailError.ClientID %>').style.display = 'block';
                isValid = false;
            }

            // Validate password
            if (password === '') {
                document.getElementById('<%= lblPasswordError.ClientID %>').textContent = 'Password is required';
                document.getElementById('<%= lblPasswordError.ClientID %>').style.display = 'block';
                isValid = false;
            } else if (password.length < 6) {
                document.getElementById('<%= lblPasswordError.ClientID %>').textContent = 'Password must be at least 6 characters';
                document.getElementById('<%= lblPasswordError.ClientID %>').style.display = 'block';
                isValid = false;
            }

            // Validate role
            if (role === 'Select') {
                document.getElementById('<%= lblError.ClientID %>').textContent = 'Please select a role';
                document.getElementById('<%= lblError.ClientID %>').style.display = 'block';
                isValid = false;
            }

            return isValid;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server" onsubmit="return validateForm();">
        <div class="container">
            <!-- Left Info Section -->
            <div class="info-section">
                <h2>WELCOME TO THE GADGET HUB!</h2>
                <p>Welcome to GadgetHub – Your Smart Tech Marketplace! GadgetHub is your one-stop destination for the latest electronics and cutting-edge gadgets. We partner with top distributors to bring you the best prices on tech products—from smartphones and smartwatches to gaming gear and home automation.</p>
                <button type="button" onclick="window.location.href='Login.aspx'">GET STARTED</button>
            </div>

            <!-- Right Register Form -->
            <div class="register-section">
                <h2>Create an Account</h2>
                
                <asp:Label ID="lblSuccess" runat="server" CssClass="success" Visible="false"></asp:Label>
                <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false"></asp:Label>
                
                <label for="txtUsername">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" placeholder="Enter username" AutoPostBack="true" OnTextChanged="txtUsername_TextChanged"></asp:TextBox>
                <asp:Label ID="lblUsernameError" runat="server" CssClass="error" Visible="false"></asp:Label>

                <label for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="Enter email" AutoPostBack="true" OnTextChanged="txtEmail_TextChanged"></asp:TextBox>
                <asp:Label ID="lblEmailError" runat="server" CssClass="error" Visible="false"></asp:Label>

                <label for="txtPassword">Password</label>
                <div class="password-container">
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter password (min 6 characters)"></asp:TextBox>
                    <span class="toggle-password" onclick="togglePasswordVisibility()">
    <i class="material-icons" style="font-size:18px;vertical-align:middle">visibility</i>
</span>
                </div>
                <asp:Label ID="lblPasswordError" runat="server" CssClass="error" Visible="false"></asp:Label>

                <label for="ddlRole">Role</label>
                <asp:DropDownList ID="ddlRole" runat="server">
                    <asp:ListItem Text="Select Role" Value="Select" />
                    <asp:ListItem Text="Customer" Value="Customer" />
                    <asp:ListItem Text="Admin" Value="Admin" />
                    <asp:ListItem Text="Distributor" Value="Distributor" />
                </asp:DropDownList>

                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="register-btn" OnClick="btnRegister_Click" />
                <asp:Label ID="Label1" runat="server" CssClass="success-message" Visible="false" />
               
                <div class="login-link">
                    Already have an account? <a href="Login.aspx">Login here</a>
                </div>
            </div>
        </div>
    </form>
    <script>
    function togglePasswordVisibility() {
    const passwordField = document.getElementById('<%= txtPassword.ClientID %>');
    const eyeIcon = document.querySelector('.toggle-password i');
    
    if (passwordField.type === 'password') {
        passwordField.type = 'text';
        eyeIcon.textContent = 'visibility_off'; // Eye with slash icon
    } else {
        passwordField.type = 'password';
        eyeIcon.textContent = 'visibility'; // Regular eye icon
    }
        }
</script>
</body>
</html>