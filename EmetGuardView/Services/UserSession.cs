using Model;

namespace EmetGuardView.Services
{
    /// <summary>
    /// נוסף בגרסה 6.
    /// השירות שזוכר מי הגולש שנכנס לאתר, ומלווה אותו בכל הדפים.
    /// השירות נרשם בקובץ ההפעלה, ונוצר עצם אחד לכל חיבור של דפדפן, כלומר לכל לשונית פתוחה.
    /// כל דף שמבקש את השירות מקבל את אותו עצם, ולכן כל הדפים רואים את אותו משתמש.
    /// השירות נמצא בתצוגה ולא בשכבת השירות, כי שכבת השירות לא זוכרת מי שלח את הבקשה הקודמת.
    /// השירות רק קובע מה מוצג למשתמש. הוא לא הגנה: הרשאות אמיתיות נבדקות גם בשכבת השירות.
    /// </summary>
    public class UserSession
    {
        // פרטי המשתמש המחובר. אפשר לקרוא אותם מכל דף, אבל לשנות אותם רק דרך הפעולות של המחלקה.
        // הסיסמה לא נשמרת כאן, כי אין בה צורך אחרי הכניסה
        public int UserId { get; private set; }
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public int RoleId { get; private set; }
        public string RoleName { get; private set; } = string.Empty;

        // נוסף בגרסה 13: תמונת הפרופיל, מוכנה להצגה בתגית img.
        // ריקה אם למשתמש אין תמונה, ואז מוצגת האות הראשונה של שם המשתמש
        public string ProfileImageUrl { get; private set; } = string.Empty;

        // נוסף בגרסה 13: שמירת תמונת הפרופיל שהגיעה מה-API כמערך של בתים.
        // תגית img לא יודעת לקבל בתים, ולכן הופכים אותם לכתובת מסוג data:
        // הכתובת כוללת את סוג הקובץ ואת הבתים עצמם, כתובים כטקסט בשיטת Base64
        public void SetProfileImage(byte[]? image)
        {
            if (image == null)
            {
                ProfileImageUrl = string.Empty;
            }
            else
            {
                ProfileImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String(image);
            }

            if (OnChange != null)
            {
                OnChange.Invoke();
            }
        }

        // האם יש משתמש מחובר. מזהה של משתמש אמיתי תמיד גדול מ-0
        public bool IsLoggedIn => UserId > 0;

        // אירוע שמודיע לכל מי שנרשם אליו שהמשתמש המחובר השתנה: מישהו נכנס או יצא.
        // למשל, הסרגל העליון נרשם לאירוע, וכך הוא מתעדכן מיד אחרי כניסה או יציאה.
        // סימן השאלה אומר שייתכן שאף אחד לא נרשם לאירוע
        public event Action? OnChange;

        // שמירת פרטי המשתמש אחרי כניסה מוצלחת
        public void Login(User user)
        {
            UserId = user.Id;
            Username = user.Username;
            Email = user.Email;
            RoleId = user.RoleId;
            RoleName = user.RoleName;

            // מפעילים את האירוע: כל רכיב שנרשם אליו, למשל הסרגל העליון, מקבל הודעה שמשתמש נכנס ומתעדכן.
            // קודם בודקים שמישהו נרשם לאירוע. אם אף אחד לא נרשם, האירוע ריק, והפעלה שלו הייתה זורקת חריגה
            if (OnChange != null)
            {
                OnChange.Invoke();
            }
        }

        // ניקוי פרטי המשתמש ביציאה מהחשבון
        public void Logout()
        {
            UserId = 0;
            Username = string.Empty;
            Email = string.Empty;
            RoleId = 0;
            RoleName = string.Empty;
            ProfileImageUrl = string.Empty;

            // מפעילים את האירוע, כדי שכל מי שנרשם אליו יידע שהמשתמש יצא. גם כאן בודקים קודם שמישהו נרשם
            if (OnChange != null)
            {
                OnChange.Invoke();
            }
        }
    }
}
