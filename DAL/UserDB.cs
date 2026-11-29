using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL
{
    /// <summary>
    /// נוסף בגרסה 3. בגרסה 7 נוספה הצפנה חד כיוונית של הסיסמאות.
    /// בגרסה 10 נוספו הודעות בקונסולה על כל פעולה מול הטבלה. הסיסמה לא מודפסת אף פעם.
    /// בגרסה 12 נוספו קריאת העמודה IsActive, הפיכת משתמש לפעיל או ללא פעיל, וחסימת כניסה של משתמש לא פעיל.
    /// כל השאילתות מול טבלת המשתמשים נמצאות כאן, ורק כאן.
    /// שכבת השירות לא כותבת שאילתות בעצמה: היא קוראת לפעולות של המחלקה הזו.
    /// כל פעולה פותחת חיבור משלה, מריצה שאילתה אחת וסוגרת את החיבור.
    /// כל הערכים שמגיעים מהמשתמש מועברים כפרמטרים, ולא מודבקים לתוך טקסט השאילתה.
    /// כך המשתמש לא יכול להחדיר פקודות משלו לבסיס הנתונים.
    /// </summary>
    public class UserDB
    {
        // מחרוזת החיבור לבסיס הנתונים. מתקבלת פעם אחת בבנאי ולא משתנה
        private readonly string connectionString;

        // שליפה משותפת לכל הפעולות שמחזירות משתמש:
        // טבלת המשתמשים מצורפת לטבלת התפקידים, כדי לקבל גם את שם התפקיד ולא רק את המזהה שלו
        private const string SelectUserSql = @"
            SELECT u.UserID, u.Username, u.Email, u.PasswordHash, u.RoleID, r.RoleName, u.CreatedAt, u.IsActive
            FROM Users u
            INNER JOIN Roles r ON u.RoleID = r.RoleID";

        /// <param name="connectionString">מחרוזת חיבור מלאה, כולל שם בסיס הנתונים</param>
        public UserDB(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// הוספת משתמש חדש. מזהה התפקיד נמצא לפי שם התפקיד
        /// </summary>
        /// <returns>המזהה שבסיס הנתונים נתן למשתמש החדש</returns>
        public async Task<int> AddUserAsync(User user, string roleName = "Student")
        {
            // ההוספה והחיפוש של מזהה התפקיד נעשים בשאילתה אחת:
            // הערכים של המשתמש נלקחים מהפרמטרים, ומזהה התפקיד נלקח מטבלת התפקידים
            string sql = @"
                INSERT INTO Users (Username, Email, PasswordHash, RoleID)
                SELECT @Username, @Email, @Password, RoleID
                FROM Roles
                WHERE RoleName = @RoleName;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@Email", user.Email);
            // נוסף בגרסה 7: בבסיס הנתונים נשמר ערך מוצפן חד כיווני של הסיסמה, ולא הסיסמה עצמה.
            // הפעולה מוסיפה לכל סיסמה מלח אקראי, ולכן לשתי סיסמאות זהות יש ערך שמור שונה
            command.Parameters.AddWithValue("@Password", BCrypt.Net.BCrypt.HashPassword(user.Password));
            command.Parameters.AddWithValue("@RoleName", roleName);

            // הפקודה מחזירה את מספר השורות שנוספו
            int rows = await command.ExecuteNonQueryAsync();

            // אם התפקיד לא קיים בטבלת התפקידים, לא נוספה אף שורה
            if (rows == 0)
                throw new InvalidOperationException($"Role '{roleName}' not found.");

            // המזהה שבסיס הנתונים יצר לשורה החדשה נשמר בתוך העצם ומוחזר
            user.Id = (int)command.LastInsertedId;
            Console.WriteLine($"[Register] New user added: {user.Username} (id {user.Id}, role {roleName})");
            return user.Id;
        }

        /// <summary>
        /// בדיקה אם שם משתמש כבר תפוס
        /// </summary>
        public async Task<bool> UsernameExistsAsync(string username)
        {
            // השאילתה מחזירה 1 אם נמצאה לפחות שורה אחת, ו-0 אם לא
            string sql = "SELECT EXISTS(SELECT 1 FROM Users WHERE Username = @Username);";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Username", username);

            return Convert.ToInt64(await command.ExecuteScalarAsync()) == 1;
        }

        /// <summary>
        /// בדיקה אם אימייל כבר תפוס
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            string sql = "SELECT EXISTS(SELECT 1 FROM Users WHERE Email = @Email);";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Email", email);

            return Convert.ToInt64(await command.ExecuteScalarAsync()) == 1;
        }

        /// <summary>
        /// בדיקת התחברות
        /// </summary>
        /// <returns>המשתמש אם השם והסיסמה נכונים, אחרת ערך ריק</returns>
        public async Task<User?> CheckLoginAsync(string username, string password)
        {
            string sql = SelectUserSql + " WHERE u.Username = @Username;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Username", username);

            // קורא התוצאות עובר על השורות שחזרו, שורה אחרי שורה.
            // אם אין אף שורה, שם המשתמש לא קיים
            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                Console.WriteLine($"[Login] Failed, username not found: {username}");
                return null;
            }

            User user = ReadUser(reader);

            // נוסף בגרסה 12: משתמש שהמנהל הפך ללא פעיל לא יכול להיכנס, גם אם הסיסמה נכונה
            if (!user.IsActive)
            {
                Console.WriteLine($"[Login] Failed, user is not active: {username}");
                return null;
            }

            // בגרסה 7: בעמודת הסיסמה שמור ערך מוצפן, ולכן אי אפשר להשוות אותו לסיסמה שהוקלדה.
            // הפעולה מצפינה את הסיסמה שהוקלדה עם אותו מלח ששמור בתוך הערך, ובודקת שהתוצאה זהה.
            // הבדיקה נעשית בקוד ולא בשאילתה, ומבחינה בין אותיות גדולות לקטנות
            if (BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                Console.WriteLine($"[Login] Success: {user.Username} ({user.RoleName})");
                return user;
            }
            Console.WriteLine($"[Login] Failed, wrong password: {username}");
            return null;
        }

        /// <summary>
        /// שליפת משתמש לפי מזהה
        /// </summary>
        /// <returns>המשתמש, או ערך ריק אם לא נמצא</returns>
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            string sql = SelectUserSql + " WHERE u.UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserID", userId);

            using var reader = await command.ExecuteReaderAsync();
            // אם נמצאה שורה, הופכים אותה לעצם משתמש. אחרת, אין משתמש עם המזהה הזה
            if (await reader.ReadAsync())
            {
                Console.WriteLine($"[Users] Read user by id {userId}");
                return ReadUser(reader);
            }
            Console.WriteLine($"[Users] No user with id {userId}");
            return null;
        }

        /// <summary>
        /// שליפת כל המשתמשים עם שם התפקיד, ממוינים לפי שם משתמש
        /// </summary>
        public async Task<List<User>> GetAllUsersAsync()
        {
            string sql = SelectUserSql + " ORDER BY u.Username;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);

            // כל שורה שחוזרת הופכת לעצם משתמש ונוספת לרשימה
            var users = new List<User>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                users.Add(ReadUser(reader));

            Console.WriteLine($"[Users] Read {users.Count} users");
            return users;
        }

        /// <summary>
        /// ספירת משתמשים לכל תפקיד.
        /// הצירוף נעשה מצד טבלת התפקידים, כך שגם תפקיד בלי משתמשים יופיע, עם 0
        /// </summary>
        /// <returns>מילון: שם התפקיד ומספר המשתמשים בו</returns>
        public async Task<Dictionary<string, int>> CountUsersByRoleAsync()
        {
            // קיבוץ לפי תפקיד, וספירה של המשתמשים בכל קבוצה
            string sql = @"
                SELECT r.RoleName, COUNT(u.UserID) AS UserCount
                FROM Roles r
                LEFT JOIN Users u ON u.RoleID = r.RoleID
                GROUP BY r.RoleID, r.RoleName
                ORDER BY r.RoleID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);

            // המפתח במילון הוא שם התפקיד, והערך הוא מספר המשתמשים
            var counts = new Dictionary<string, int>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                counts[reader.GetString(reader.GetOrdinal("RoleName"))] = Convert.ToInt32(reader["UserCount"]);

            return counts;
        }

        /// <summary>
        /// שינוי תפקיד של משתמש, לפי שם התפקיד החדש
        /// </summary>
        /// <returns>אמת אם המשתמש והתפקיד נמצאו</returns>
        public async Task<bool> UpdateUserRoleAsync(int userId, string roleName)
        {
            // עדכון עם צירוף: מזהה התפקיד החדש נלקח מטבלת התפקידים לפי השם שלו
            string sql = @"
                UPDATE Users u
                INNER JOIN Roles r ON r.RoleName = @RoleName
                SET u.RoleID = r.RoleID
                WHERE u.UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@RoleName", roleName);
            command.Parameters.AddWithValue("@UserID", userId);

            // אם לא עודכנה אף שורה, המשתמש או התפקיד לא נמצאו
            bool updated = await command.ExecuteNonQueryAsync() > 0;
            if (updated)
            {
                Console.WriteLine($"[Users] Role of user {userId} changed to {roleName}");
            }
            else
            {
                Console.WriteLine($"[Users] Role change failed: user {userId} or role {roleName} not found");
            }
            return updated;
        }

        /// <summary>
        /// נוסף בגרסה 12. הפיכת משתמש לפעיל או ללא פעיל. במערכת לא מוחקים משתמשים, אלא משנים את העמודה IsActive
        /// </summary>
        /// <returns>אמת אם המשתמש נמצא</returns>
        public async Task<bool> SetUserActiveAsync(int userId, bool isActive)
        {
            string sql = "UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@IsActive", isActive);
            command.Parameters.AddWithValue("@UserID", userId);

            bool updated = await command.ExecuteNonQueryAsync() > 0;
            if (updated)
            {
                Console.WriteLine($"[Users] User {userId} active = {isActive}");
            }
            else
            {
                Console.WriteLine($"[Users] Active change failed: no user with id {userId}");
            }
            return updated;
        }

        /// <summary>
        /// נוסף בגרסה 13. שמירת תמונת פרופיל בעמודה ProfileImage, מסוג BLOB.
        /// התמונה מגיעה כמערך של בתים (byte[]), ונשמרת בבסיס הנתונים כמו שהיא
        /// </summary>
        /// <returns>אמת אם המשתמש נמצא</returns>
        public async Task<bool> UpdateProfileImageAsync(int userId, byte[] image)
        {
            string sql = "UPDATE Users SET ProfileImage = @Image WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            // מערך הבתים מועבר כפרמטר, בדיוק כמו טקסט או מספר
            command.Parameters.AddWithValue("@Image", image);
            command.Parameters.AddWithValue("@UserID", userId);

            bool updated = await command.ExecuteNonQueryAsync() > 0;
            if (updated)
            {
                Console.WriteLine($"[Users] Profile image of user {userId} saved ({image.Length} bytes)");
            }
            else
            {
                Console.WriteLine($"[Users] Profile image failed: no user with id {userId}");
            }
            return updated;
        }

        /// <summary>
        /// נוסף בגרסה 13. שליפת תמונת הפרופיל של משתמש.
        /// התמונה לא נמצאת בשליפה המשותפת של המשתמשים, כי אז כל רשימת משתמשים הייתה כוללת את כל התמונות
        /// </summary>
        /// <returns>מערך הבתים של התמונה, או ערך ריק אם אין למשתמש תמונה</returns>
        public async Task<byte[]?> GetProfileImageAsync(int userId)
        {
            string sql = "SELECT ProfileImage FROM Users WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserID", userId);

            // התוצאה היא ערך אחד. אם אין משתמש כזה מתקבל null,
            // ואם למשתמש אין תמונה מתקבל DBNull, כלומר ערך ריק בבסיס הנתונים
            object? result = await command.ExecuteScalarAsync();
            if (result == null || result == DBNull.Value)
            {
                return null;
            }
            return (byte[])result;
        }

        /// <summary>
        /// עדכון סיסמה
        /// </summary>
        /// <returns>אמת אם המשתמש נמצא</returns>
        public async Task<bool> UpdatePasswordAsync(int userId, string newPassword)
        {
            string sql = "UPDATE Users SET PasswordHash = @Password WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            // נוסף בגרסה 7: גם סיסמה חדשה נשמרת כערך מוצפן
            command.Parameters.AddWithValue("@Password", BCrypt.Net.BCrypt.HashPassword(newPassword));
            command.Parameters.AddWithValue("@UserID", userId);

            bool updated = await command.ExecuteNonQueryAsync() > 0;
            if (updated)
            {
                Console.WriteLine($"[Users] Password of user {userId} updated");
            }
            else
            {
                Console.WriteLine($"[Users] Password update failed: no user with id {userId}");
            }
            return updated;
        }

        /// <summary>
        /// עדכון אימייל. אם האימייל כבר שייך למשתמש אחר, בסיס הנתונים יזרוק שגיאה, כי העמודה מוגדרת ייחודית
        /// </summary>
        /// <returns>אמת אם המשתמש נמצא</returns>
        public async Task<bool> UpdateEmailAsync(int userId, string newEmail)
        {
            string sql = "UPDATE Users SET Email = @Email WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Email", newEmail);
            command.Parameters.AddWithValue("@UserID", userId);

            bool updated = await command.ExecuteNonQueryAsync() > 0;
            if (updated)
            {
                Console.WriteLine($"[Users] Email of user {userId} changed to {newEmail}");
            }
            else
            {
                Console.WriteLine($"[Users] Email update failed: no user with id {userId}");
            }
            return updated;
        }

        /// <summary>
        /// מחיקת משתמש. מורה שיצר שיעורים לא יימחק, כי טבלת השיעורים מוגדרת עם מניעת מחיקה
        /// </summary>
        /// <returns>אמת אם המשתמש נמחק</returns>
        public async Task<bool> DeleteUserAsync(int userId)
        {
            string sql = "DELETE FROM Users WHERE UserID = @UserID;";

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@UserID", userId);

            bool deleted = await command.ExecuteNonQueryAsync() > 0;
            if (deleted)
            {
                Console.WriteLine($"[Users] User {userId} deleted");
            }
            else
            {
                Console.WriteLine($"[Users] Delete failed: no user with id {userId}");
            }
            return deleted;
        }

        // הופך שורה מהשליפה המשותפת לעצם משתמש.
        // הפעולה משותפת לכל השליפות, כדי שקריאת העמודות תיכתב פעם אחת בלבד
        private static User ReadUser(DbDataReader reader)
        {
            // מועד ההרשמה יכול להיות ריק, ולכן בודקים אותו לפני הקריאה.
            // אם הוא ריק, משתמשים בערך המינימלי של תאריך
            int createdAtIndex = reader.GetOrdinal("CreatedAt");
            DateTime createdAt = DateTime.MinValue;
            if (!reader.IsDBNull(createdAtIndex))
            {
                createdAt = reader.GetDateTime(createdAtIndex);
            }

            User user = new User(
                reader.GetInt32(reader.GetOrdinal("UserID")),
                reader.GetString(reader.GetOrdinal("Username")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetString(reader.GetOrdinal("PasswordHash")),
                reader.GetInt32(reader.GetOrdinal("RoleID")),
                reader.GetString(reader.GetOrdinal("RoleName")),
                createdAt);

            // נוסף בגרסה 12: האם המשתמש פעיל. העמודה שומרת 1 או 0, והקורא הופך אותה לאמת או שקר
            user.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
            return user;
        }
    }
}
