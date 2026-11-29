using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace EmetGuardAPI.Controllers
{
    /// <summary>
    /// נוסף בגרסה 3.
    /// נקודות הקצה של טבלת המשתמשים. כל פעולה מפעילה שאילתה אחת ממחלקת הגישה למשתמשים.
    /// הבקר מקבל בקשה ברשת, קורא לשכבת הגישה לנתונים ומחזיר תשובה עם קוד מצב מתאים.
    /// </summary>
    // השורות שבסוגריים מרובעים נותנות למחלקה הגדרות מיוחדות:
    // הראשונה מסמנת שזה בקר של שכבת השירות, ומפעילה בדיקה אוטומטית של הבקשות שמגיעות אליו.
    // השנייה קובעת את תחילת הכתובת של כל הפעולות בבקר. במקום הסוגריים נכנס שם המחלקה בלי המילה שבסוף השם
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserDB userDB;

        // מחלקת הגישה למשתמשים מגיעה אוטומטית מהרישום בקובץ ההפעלה.
        // הבקר לא יוצר אותה בעצמו, ולכן גם לא צריך להכיר את מחרוזת החיבור
        public UsersController(UserDB userDB)
        {
            this.userDB = userDB;
        }

        // שליפת כל המשתמשים. מחזיר קוד 200 ואת הרשימה
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAll()
        {
            List<User> users = await userDB.GetAllUsersAsync();

            // נוסף בגרסה 7: הסיסמה, גם כשהיא מוצפנת, לא יוצאת מהשרת. מרוקנים אותה לפני השליחה
            foreach (User user in users)
            {
                user.Password = string.Empty;
            }
            return Ok(users);
        }

        // שליפת משתמש לפי מזהה. המזהה מגיע מסוף הכתובת וחייב להיות מספר שלם.
        // מחזיר 404 אם המשתמש לא נמצא
        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            User? user = await userDB.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // נוסף בגרסה 7: הסיסמה לא יוצאת מהשרת
            user.Password = string.Empty;
            return Ok(user);
        }

        // בדיקה אם שם משתמש תפוס. מחזיר אמת או שקר
        [HttpGet("exists/{username}")]
        public async Task<ActionResult<bool>> UsernameExists(string username)
        {
            return Ok(await userDB.UsernameExistsAsync(username));
        }

        // בדיקה אם אימייל תפוס. מחזיר אמת או שקר
        [HttpGet("email-exists/{email}")]
        public async Task<ActionResult<bool>> EmailExists(string email)
        {
            return Ok(await userDB.EmailExistsAsync(email));
        }

        // ספירת המשתמשים בכל תפקיד
        [HttpGet("count-by-role")]
        public async Task<ActionResult<Dictionary<string, int>>> CountByRole()
        {
            return Ok(await userDB.CountUsersByRoleAsync());
        }

        // הוספת משתמש חדש.
        // פרטי המשתמש מגיעים בגוף הבקשה: שם משתמש, אימייל וסיסמה.
        // שם התפקיד מגיע בכתובת, וברירת המחדל היא תלמיד
        [HttpPost]
        public async Task<ActionResult<User>> Add([FromBody] User user, [FromQuery] string roleName = "Student")
        {
            // נוסף בגרסה 11: בדיקת תקינות גם בשרת, בעזרת אותה מחלקה שהדף משתמש בה.
            // הדף כבר בודק, אבל אפשר לשלוח בקשה ל-API גם בלי הדף, למשל מקובץ ה-http.
            // הבדיקה בדף היא נוחות למשתמש, והבדיקה כאן היא הגנה
            List<string> errors = UserValidator.Validate(user);
            if (errors.Count > 0)
            {
                // קוד 400: בקשה שגויה. התשובה כוללת את רשימת כל השגיאות
                Console.WriteLine($"[Register] Failed, invalid data: {user.Username}");
                return BadRequest(errors);
            }

            // קוד 409: שם המשתמש או האימייל כבר תפוסים.
            // נוסף בגרסה 10: הודעה בקונסולה על כל הרשמה שנכשלה
            if (await userDB.UsernameExistsAsync(user.Username))
            {
                Console.WriteLine($"[Register] Failed, username taken: {user.Username}");
                return Conflict("Username already exists.");
            }

            if (await userDB.EmailExistsAsync(user.Email))
            {
                Console.WriteLine($"[Register] Failed, email taken: {user.Email}");
                return Conflict("Email already exists.");
            }

            try
            {
                await userDB.AddUserAsync(user, roleName);
            }
            catch (InvalidOperationException ex)
            {
                // תפקיד שלא קיים בטבלת התפקידים: קוד 400, בקשה שגויה
                Console.WriteLine($"[Register] Failed, role not found: {roleName}");
                return BadRequest(ex.Message);
            }

            // קוד 201: המשתמש נוצר. התשובה כוללת את המשתמש ואת הכתובת שבה אפשר לשלוף אותו
            // נוסף בגרסה 7: לא מחזירים את הסיסמה שהמשתמש שלח
            user.Password = string.Empty;
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // התחברות. גוף הבקשה: שם משתמש וסיסמה.
        // מחזיר את המשתמש אם הפרטים נכונים, וקוד 401 אם לא
        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] User credentials)
        {
            // שולחים לשכבת הגישה לנתונים את שם המשתמש והסיסמה שהגיעו בגוף הבקשה,
            // ומחכים לתשובה מבסיס הנתונים.
            // התשובה היא המשתמש עם התפקיד שלו אם השם והסיסמה נכונים, וערך ריק אם לא.
            // סימן השאלה אחרי שם המחלקה אומר שהמשתנה יכול להיות ריק, ולכן בשורה הבאה בודקים אותו
            User? user = await userDB.CheckLoginAsync(credentials.Username, credentials.Password);
            if (user == null)
            {
                return Unauthorized();
            }

            // נוסף בגרסה 7: הסיסמה המוצפנת לא יוצאת מהשרת. התצוגה צריכה רק את פרטי המשתמש והתפקיד
            user.Password = string.Empty;
            return Ok(user);
        }

        // שינוי תפקיד. שם התפקיד החדש מגיע בכתובת.
        // קוד 204: העדכון הצליח ואין תוכן להחזיר
        [HttpPut("{id:int}/role")]
        public async Task<IActionResult> UpdateRole(int id, [FromQuery] string roleName)
        {
            // אם לא עודכנה אף שורה, המשתמש לא נמצא: קוד 404
            bool updated = await userDB.UpdateUserRoleAsync(id, roleName);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // נוסף בגרסה 12: הפיכת משתמש לפעיל או ללא פעיל. הערך החדש מגיע בכתובת: true או false
        [HttpPut("{id:int}/active")]
        public async Task<IActionResult> SetActive(int id, [FromQuery] bool isActive)
        {
            // אם לא עודכנה אף שורה, המשתמש לא נמצא: קוד 404
            bool updated = await userDB.SetUserActiveAsync(id, isActive);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // עדכון סיסמה. גוף הבקשה: הסיסמה החדשה כמחרוזת בין מירכאות
        [HttpPut("{id:int}/password")]
        public async Task<IActionResult> UpdatePassword(int id, [FromBody] string newPassword)
        {
            // נוסף בגרסה 13: גם סיסמה חדשה חייבת לעמוד בכללים של UserValidator
            string error = UserValidator.ValidatePassword(newPassword);
            if (error != "")
            {
                return BadRequest(error);
            }

            // אם לא עודכנה אף שורה, המשתמש לא נמצא: קוד 404
            bool updated = await userDB.UpdatePasswordAsync(id, newPassword);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // נוסף בגרסה 13: שליפת תמונת הפרופיל.
        // מערך הבתים נשלח ב-JSON כמחרוזת Base64. מחזיר 404 אם למשתמש אין תמונה
        [HttpGet("{id:int}/image")]
        public async Task<ActionResult<byte[]>> GetProfileImage(int id)
        {
            byte[]? image = await userDB.GetProfileImageAsync(id);
            if (image == null)
            {
                return NotFound();
            }
            return Ok(image);
        }

        // נוסף בגרסה 13: שמירת תמונת פרופיל. גוף הבקשה: מערך הבתים של התמונה, כמחרוזת Base64 בין מירכאות
        [HttpPut("{id:int}/image")]
        public async Task<IActionResult> UpdateProfileImage(int id, [FromBody] byte[] image)
        {
            // הגנה: תמונה ריקה או גדולה מ-1 מגה בייט לא נשמרת
            if (image.Length == 0 || image.Length > MaxImageBytes)
            {
                return BadRequest("Image must be between 1 byte and 1 MB.");
            }

            // אם לא עודכנה אף שורה, המשתמש לא נמצא: קוד 404
            bool updated = await userDB.UpdateProfileImageAsync(id, image);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // הגודל המקסימלי של תמונת פרופיל: מגה בייט אחד
        private const int MaxImageBytes = 1024 * 1024;

        // עדכון אימייל. גוף הבקשה: האימייל החדש כמחרוזת בין מירכאות.
        // קודם בודקים שהאימייל לא שייך למשתמש אחר
        [HttpPut("{id:int}/email")]
        public async Task<IActionResult> UpdateEmail(int id, [FromBody] string newEmail)
        {
            if (await userDB.EmailExistsAsync(newEmail))
                return Conflict("Email already exists.");

            // אם לא עודכנה אף שורה, המשתמש לא נמצא: קוד 404
            bool updated = await userDB.UpdateEmailAsync(id, newEmail);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // מחיקת משתמש לפי מזהה
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            // אם לא נמחקה אף שורה, המשתמש לא נמצא: קוד 404
            bool deleted = await userDB.DeleteUserAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
