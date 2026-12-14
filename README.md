<div dir="rtl">

# EmetGuard: פרויקט דוגמה

פרויקט זה הוא פרויקט דוגמה שמטרתו להראות, שלב אחר שלב, איך בונים פרויקט גמר בהנדסת תוכנה בארבע שכבות: Model, DAL, API ו-View, עם Blazor Server, ASP.NET Core Web API ו-MySQL.

**[לאתר הפרויקט: חלקי החובה, גרסאות, נספחים ומצגות](https://ciznerguy.github.io/EmetGuard/)**

## גרסאות ומדריכים

הפרויקט נבנה בשלבים. כל גרסה מוסיפה שלב אחד, ולכל גרסה מצורף מדריך שמסביר מה נעשה בה.

| גרסה | מה נוסף | קוד | מדריך |
|---|---|---|---|
| 1 | מבנה ראשוני של ארבע שכבות | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v1) | [מדריך יצירת פרויקט ראשוני](https://github.com/ciznerguy/EmetGuard/releases/download/v1/v1-initial-project-guide.pdf) |
| 2 | יצירה של בסיס הנתונים והטבלאות | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v2) | [מדריך חיבור לבסיס הנתונים](https://github.com/ciznerguy/EmetGuard/releases/download/v2/v2-database-connection-guide.pdf) |
| 3 | מחלקות Model, שאילתות משתמשים ב-DAL ו-endpoints ב-API | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v3) | [מדריך גישה לטבלת המשתמשים](https://github.com/ciznerguy/EmetGuard/releases/download/v3/v3-users-table-guide.pdf) |
| 4 | דף בית, דף הרשמה ודף כניסה בעיצוב Bootstrap | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v4) | [מדריך דף בית, הרשמה וכניסה](https://github.com/ciznerguy/EmetGuard/releases/download/v4/v4-pages-design-guide.pdf) |
| 5 | הפעלת דף ההרשמה: בדיקה שהמשתמש לא קיים ושמירה בבסיס הנתונים | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v5) | [מדריך הפעלת דף ההרשמה](https://github.com/ciznerguy/EmetGuard/releases/download/v5/v5-register-logic-guide.pdf) |
| 6 | כניסה למערכת, ושירות שזוכר את המשתמש המחובר בכל הדפים | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v6) | [מדריך כניסה ושירות משתמש](https://github.com/ciznerguy/EmetGuard/releases/download/v6/v6-login-session-guide.pdf) |
| 7 | גיבוב סיסמאות עם BCrypt, ומשתמשים התחלתיים | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v7) | [מדריך גיבוב סיסמאות](https://github.com/ciznerguy/EmetGuard/releases/download/v7/v7-password-hashing-guide.pdf) |
| 8 | **מטלה:** רמות הרשאה ודף ראשי לכל תפקיד | מטלה לתלמידים | [הנחיות מטלה שלב 8](https://github.com/ciznerguy/EmetGuard/releases/download/v7/assignment-stage8-permissions.pdf) |
| 9 | **מטלה:** עיצוב הדפים הפנימיים | מטלה לתלמידים | [הנחיות מטלה שלב 9](https://github.com/ciznerguy/EmetGuard/releases/download/v7/assignment-stage9-inner-pages.pdf) |
| 10 | הודעות בקונסולת ה-API על הגישה לבסיס הנתונים | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v10) | [מדריך הודעות בקונסולה](https://github.com/ciznerguy/EmetGuard/releases/download/v10/v10-console-logging-guide.pdf) |
| 11 | מחלקת ולידציה משותפת: אותם כללי תקינות בדף ההרשמה וב-API | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v11) | [מדריך מחלקת ולידציה](https://github.com/ciznerguy/EmetGuard/releases/download/v11/v11-validation-guide.pdf) |
| 12 | ניהול משתמשים בדף המנהל: טבלה, חיפוש, שינוי תפקיד ומשתמש לא פעיל | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v12) | [מדריך ניהול משתמשים](https://github.com/ciznerguy/EmetGuard/releases/download/v12/v12-user-management-guide.pdf) |
| 13 | תמונת פרופיל בבסיס הנתונים (BLOB), דף עריכת פרופיל, תפריט אתר ותפריט משתמש | [לעיון בקוד](https://github.com/ciznerguy/EmetGuard/tree/v13) | [מדריך תמונת פרופיל](https://github.com/ciznerguy/EmetGuard/releases/download/v13/v13-profile-image-guide.pdf) · [מצגת](https://ciznerguy.github.io/EmetGuard/blob.html) |

**הגשה:** [הוראות הגשה שלבים 1-9](https://github.com/ciznerguy/EmetGuard/releases/download/v7/submission-stages-1-9.pdf). קישור לפרויקט ב-GitHub וסרטון הסבר הם חובה.

אפשר גם להוריד כל גרסה כקובץ zip מדף ה-[Releases](https://github.com/ciznerguy/EmetGuard/releases).

## העשרה

שלבים למי שרוצה ללמוד עוד. **הם לא חובה:** הפרויקט עומד בכל דרישות הקורס גם בלעדיהם. כדאי לגשת אליהם רק אחרי שסיימתם את שלבי הפרויקט. הקוד שלהם נמצא בגרסה העדכנית של הפרויקט (main).

| נושא | מה לומדים | מדריך |
|---|---|---|
| Remote DB | בסיס נתונים MySQL בענן (TiDB Cloud), ובחירה בקוד בין השרת המקומי לשרת בענן | [מדריך Remote DB](enrichment/remote-db-guide.pdf) |
| Website Hosting | פרסום האתר באינטרנט ב-Render עם Docker. האתר של פרויקט הדוגמה: [emetguard.onrender.com](https://emetguard.onrender.com) | [מדריך Website Hosting](enrichment/website-hosting-guide.pdf) |

## תיק הפרויקט

הספר שמתאר את הפרויקט שלכם. הבוחן קורא אותו לפני הבחינה, ולכן תיק מסודר וברור משפיע על הציון עוד לפני המפגש. **מועד הגשה: 1.3.2027.**

| חומר | מה יש בו |
|---|---|
| [מצגת: תיק פרויקט, מה ולמה](https://ciznerguy.github.io/EmetGuard/book.html) | מבנה התיק, איך בודקים אותו, ההרחבות, ואיך מתחילים |
| [הנחיות משרד החינוך לכתיבת תיק פרויקט](project-book/project-book-guidelines.pdf) | המסמך הרשמי: השער, מבנה הספר וכל הפרקים |
| [ניסוחים לדוגמה לתיק הפרויקט](project-book/project-book-wording.pdf) | פסקאות לדוגמה מתוך תיק הפרויקט של EmetGuard |

## נספחים

הסברים מורחבים על נושאים שפגשנו בדרך. ליד כל נספח מצוין באיזו גרסה פגשנו את הנושא לראשונה.

| נספח | פגשנו בגרסה |
|---|---|
| [שאלות להבנה וחזרה](https://github.com/ciznerguy/EmetGuard/releases/download/v7/review-questions.pdf) | כל הגרסאות |
| [גיבוי הפרויקט ב-Git וב-GitHub](https://github.com/ciznerguy/EmetGuard/releases/download/v1/appendix-git-backup.pdf) | 1 |
| [סרטון: איך עובדים עם הגיט של EmetGuard](#סרטון-איך-עובדים-עם-הגיט-של-emetguard) | 1 |
| [המחלקה DatabaseInitializer: אתחול בסיס הנתונים](https://github.com/ciznerguy/EmetGuard/releases/download/v2/v2-appendix-database-initializer.pdf) | 2 |
| [למה צריך מחלקת בסיס (BaseEntity)](https://github.com/ciznerguy/EmetGuard/releases/download/v3/v3-users-table-guide.pdf) | 3 |
| [תכונות ב-C#: get ו-set, ולמה לא ויתרנו על הכימוס](https://github.com/ciznerguy/EmetGuard/releases/download/v3/v3-appendix-properties.pdf) | 3 |
| [Bootstrap לעומק, עם דוגמאות מהאתר](https://github.com/ciznerguy/EmetGuard/releases/download/v4/v4-pages-design-guide.pdf) | 4 |
| [פביקון: מה זה, איך יוצרים ואיך מעלים לאתר](https://github.com/ciznerguy/EmetGuard/releases/download/v4/v4-appendix-favicon.pdf) | 4 |
| [איך משתמשים במחלקה בלי ליצור עצם: פעולות static](https://github.com/ciznerguy/EmetGuard/releases/download/v11/v11-appendix-static.pdf) | 11 |

### מצגת: חלקי הפרויקט (הכנה למבחן)

ארבע השכבות של הפרויקט, תפקיד כל אחת ואיך הן מדברות זו עם זו, לפי שלבים 1-9. המצגת כוללת הנפשות.

[לצפייה במצגת](https://ciznerguy.github.io/EmetGuard/parts.html)

מעבר בין שקפים בחיצים במקלדת או בכפתורים בתחתית המסך.

### מצגת: מחלקת ולידציה (גרסה 11)

למה רק בדיקה בדף לא מספיקה, איפה המחלקה UserValidator יושבת, הכללים, הקוד, והשימוש בדף ההרשמה וב-API. המצגת כוללת הנפשות.

[לצפייה במצגת](https://ciznerguy.github.io/EmetGuard/validation.html)

### סרטון: איך עובדים עם הגיט של EmetGuard

סרטון קצר, בלי קול: הדף הראשי, מעבר בין הגרסאות, המדריך של כל גרסה והנספחים.

https://github.com/user-attachments/assets/e67dbaf8-90ac-417f-8dd4-0d96cc923746

</div>
