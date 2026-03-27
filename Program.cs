using System.Data.SQLite;

string dbPath = @"C:\Users\MrVex\Downloads\Console.db";
string connectionString = $"Data Source={dbPath};";
var connection = new SQLiteConnection(connectionString);

try
{
    connection.Open();
    var query = "CREATE TABLE IF NOT EXISTS \"Users\" (\r\n\t\"Id\" INTEGER NOT NULL,\r\n\t\"Name\" TEXT NOT NULL,\r\n\t\"Email\" TEXT NOT NULL,\r\n\t\"Username\" TEXT NOT NULL,\r\n\t\"Password\" TEXT NOT NULL,\r\n\t\"Role\" TEXT NOT NULL,\r\n\tPRIMARY KEY (\"Id\")\r\n)\r\n;\r\n";
    new SQLiteCommand(query, connection).ExecuteNonQuery();
    //TODO: please siparate the Users and Admins
    //adminSYS();
    adminPanel("niga");

}
catch (Exception ex)
{
    Console.WriteLine("❌ Error: " + ex.Message);
}
void loginValidate(string userName, string passWord)
{
    Console.Clear();
    string query = $"SELECT Password FROM Users WHERE Username=@username;";
    var isusrNameValid = new SQLiteCommand(query, connection);
    isusrNameValid.Parameters.AddWithValue("@username", userName);
    var storedHash = isusrNameValid.ExecuteScalar() as string;
    bool isvalid = storedHash != null && BCrypt.Net.BCrypt.EnhancedVerify(passWord, storedHash);
    switch (storedHash != null, isvalid)
    {
        case (true, true):
            adminPanel(userName);
            break;
        case (true, false):
            string invalidPassword = "Opps!! Password is Invalid";
            Auth(invalidPassword);
            break;
        default:
            string invalidUserName = "Opps!! Username is Invalid";
            Auth(invalidUserName);
            break;
    }
}

void deleteUser(string loggedUser)
{
    Console.CursorVisible = true;
    var query = $"SELECT * FROM Users;";
    var Users = new SQLiteCommand(query, connection).ExecuteReader();
    Console.Clear();
    bool ifRowExists = Users.HasRows;
    switch (ifRowExists)
    {
        case true:
            main();
            break;
        default:
            Console.CursorVisible = false;
            Console.WriteLine("There is No User To Show..\nPress any key to return . . .");
            var key = Console.ReadKey().Key;
            switch (key)
            {
                default:
                    adminPanel(loggedUser);
                    break;
            }
            break;

    }
    void main()
    {
        while (Users.Read())
        {
            var row = Users.GetInt32(0);
            string name = Users.GetString(1);
            string email = Users.GetString(2);
            string username = Users.GetString(3);
            string password = Users.GetString(4);
            string role = Users.GetString(5);
            Console.WriteLine("+====={ADMIN PANEL - DELETE USER}=====+");
            Console.WriteLine($"Row: {row}\nName: {name}\nEmail: {email}\nUsername: {username}\nPassword(hashed): {password}\nRole: {role}\n");
            Console.WriteLine("Enter the Row Number To Delete The User:");
            Console.WriteLine("+=====================================+");
            Console.SetCursorPosition(41, 8);
            string rowSelected = Convert.ToString(Console.ReadLine());
            var query1 = $"DELETE FROM Users WHERE id={rowSelected};";
            var deleteUser = new SQLiteCommand(query1, connection).ExecuteScalar();
            Console.WriteLine(deleteUser);

        }
    }
}

void ShowUser(string loggedUser)
{
    Console.CursorVisible = false;
    var query = $"SELECT * FROM Users;";
    var Users = new SQLiteCommand(query, connection).ExecuteReader();
    Console.Clear();
    bool ifRowExists = Users.HasRows;
    switch (ifRowExists)
    {
        case true:
            main();
            break;
        default:
            Console.CursorVisible = false;
            Console.WriteLine("There is No User To Show..\nPress any key to return . . .");
            break;

    }
    void main()
    {
        while (Users.Read())
        {
            string row = Convert.ToString(Users.GetInt32(0));
            string name = Users.GetString(1);
            string email = Users.GetString(2);
            string username = Users.GetString(3);
            string password = Users.GetString(4);
            string role = Users.GetString(5);
            Console.WriteLine("+====={ADMIN PANEL - USERS}=====+");
            Console.Write($"Row: {row}\nName: {name}\nEmail: {email}\nUsername: {username}\nPassword(hashed): {password}\nRole: {role}\n");
            Console.WriteLine("+===============================+");
            Console.WriteLine("Press any key to return . . .");
            var key = Console.ReadKey().Key;
            switch (key)
            {
                default:
                    adminPanel(loggedUser);
                    break;
            }
        }
    }
}

void createNewUser(string loggedUser)
{
    Console.CursorVisible = true;
    Console.Clear();
    Console.WriteLine("+======={ADMIN PANEL - CREATE NEW USER}=======+");
    Console.WriteLine("First Name:");
    Console.WriteLine("Middle Name:");
    Console.WriteLine("Last Name:");
    Console.WriteLine("Email:");
    Console.WriteLine("Username:");
    Console.WriteLine("Password:");
    Console.WriteLine("Role(1=admin,2=user):");
    Console.WriteLine("+=============================================+");
    Console.SetCursorPosition(12, 1);
    var firstName = Console.ReadLine();
    Console.SetCursorPosition(13, 2);
    var middleName = Console.ReadLine();
    Console.SetCursorPosition(11, 3);
    var lastName = Console.ReadLine();
    Console.SetCursorPosition(7, 4);
    var email = Console.ReadLine();
    Console.SetCursorPosition(10, 5);
    var userName = Console.ReadLine();
    Console.SetCursorPosition(10, 6);
    var passWord = Console.ReadLine();
    Console.SetCursorPosition(22, 7);
    var role = Console.ReadLine();
    role = role switch
    {
        "1" => "admin",
        "2" => "user",
        _ => "user",
    };
    try
    {
        String passWordEnc = BCrypt.Net.BCrypt.EnhancedHashPassword(passWord);
        String Name = $"{firstName} {middleName} {lastName}";
        var query = "INSERT INTO Users (Name, Email, Username, Password, Role) " +
            "VALUES (@Name, @Email, @Username, @Password, @Role);";
        var createNewUser = new SQLiteCommand(query, connection);
        createNewUser.Parameters.AddWithValue("@Name", Name);
        createNewUser.Parameters.AddWithValue("@Email", email);
        createNewUser.Parameters.AddWithValue("@Username", userName);
        createNewUser.Parameters.AddWithValue("@Password", passWordEnc);
        createNewUser.Parameters.AddWithValue("@Role", role);
        createNewUser.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.ToString());
    }

}

void adminPanel(String userName)
{
    Console.CursorVisible = true;
    Console.Clear();
    Console.WriteLine("+=======ADMIN PANEL=======+");
    Console.WriteLine($"Hello {userName}!!, GoodDay!!");
    Console.WriteLine("[1]: Show Users");
    Console.WriteLine("[2]: Create New User");
    Console.WriteLine("[3]: Delete User");
    Console.WriteLine("[4]: Logout");
    Console.WriteLine("Enter your Choice:");
    Console.WriteLine("+=========================+");
    Console.SetCursorPosition(19, 6);
    var ans = Console.ReadLine();
    switch (ans)
    {
        case "1":
            ShowUser(userName);
            break;
        case "2":
            createNewUser(userName);
            break;
        case "3":
            deleteUser(userName);
            break;
        case "4":
            adminSYS();
            break;
        default:
            Console.Clear();
            Console.Write("Opps Invalid Input!!");
            break;
    }
}

void Auth(string? err = null)
{
    Console.CursorVisible = true;
    Console.Clear();
    Console.WriteLine("+=======LOGIN DASHBOARD=======+");
    Console.WriteLine("Username:");
    Console.WriteLine("Password:");
    Console.WriteLine("+=============================+");
    switch (err != null)
    {
        case true:
            Console.WriteLine(err);
            break;
    }
    Console.SetCursorPosition(10, 1);
    var userName = Console.ReadLine();
    Console.SetCursorPosition(10, 2);
    var passWord = Console.ReadLine();
    loginValidate(userName, passWord);
}

void adminSYS()
{
    Console.CursorVisible = true;
    Console.Clear();
    Console.WriteLine("+=======ADMINISTRATION SYSTEM=======+");
    Console.WriteLine("[1]: Login");
    Console.WriteLine("[2]: Register");
    Console.WriteLine("[3]: Exit");
    Console.WriteLine("Enter your Choice:");
    Console.WriteLine("+===================================+");
    Console.SetCursorPosition(19, 4);
    var ans = Console.ReadLine();
    switch (ans)
    {
        case "1":
            Auth();
            break;
        case "2":
            Console.Clear();
            Console.Write("you choosed 2");
            break;
        case "3":
            Console.Clear();
            Console.Write("Byebye!!");
            break;
        default:
            Console.Clear();
            Console.Write("Opps Invalid Input!!");
            break;
    }
}
