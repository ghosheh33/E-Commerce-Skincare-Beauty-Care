// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace E_Commerce_Skincare_Beauty_Care.Models
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // 1. توليد رابط إعادة التعيين (هذا الكود موجود عندك بالفعل)
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code },
                    protocol: Request.Scheme);

                // =========================================================
                // 2. تصميم قالب الإيميل (HTML Email Template) بألوان "شذى"
                // =========================================================
                string emailBody = $@"
<!DOCTYPE html>
<html dir='rtl' lang='ar'>
<head>
    <meta charset='UTF-8'>
</head>
<body style='margin: 0; padding: 0; font-family: Arial, Helvetica, sans-serif; background-color: #FBF9F5; direction: rtl;'>
    <table border='0' cellpadding='0' cellspacing='0' width='100%' style='background-color: #FBF9F5; padding: 40px 10px;'>
        <tr>
            <td align='center'>
                <!-- الحاوية الرئيسية للرسالة -->
                <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width: 600px; background-color: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 4px 15px rgba(59,89,61,0.08); border: 1px solid #EBF0EB;'>
                    
                    <!-- الترويسة (Header) -->
                    <tr>
                        <td align='center' style='background-color: #8A9A86; padding: 35px 20px;'>
                            <h1 style='color: #ffffff; margin: 0; font-size: 26px; font-weight: bold;'>شذى للمنتجات الطبيعية</h1>
                            <p style='color: #EBF0EB; margin: 8px 0 0 0; font-size: 13px; letter-spacing: 1px;'>نقاء الطبيعة بين يديكِ</p>
                        </td>
                    </tr>

                    <!-- محتوى الرسالة (Body) -->
                    <tr>
                        <td align='center' style='padding: 40px 30px;'>
                            <div style='display: inline-block; padding: 15px; background-color: #EBF0EB; border-radius: 50%; margin-bottom: 20px;'>
                                <img src='https://cdn-icons-png.flaticon.com/512/6146/6146586.png' width='40' height='40' alt='قفل' style='display: block;' />
                            </div>
                            
                            <h2 style='color: #2D3748; font-size: 22px; margin-top: 0; margin-bottom: 20px;'>طلب إعادة تعيين كلمة المرور</h2>
                            
                            <p style='color: #4A5568; font-size: 15px; line-height: 1.8; margin-bottom: 30px; text-align: center;'>
                                أهلاً بكِ،<br><br>
                                لقد تلقينا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك في متجر شذى. 
                                إذا كنتِ أنتِ من قام بهذا الطلب، يرجى الضغط على الزر أدناه لإنشاء كلمة مرور جديدة بأمان.
                            </p>
                            
                            <!-- زر التفعيل -->
                            <a href='{HtmlEncoder.Default.Encode(callbackUrl)}' style='display: inline-block; background-color: #8A9A86; color: #ffffff; text-decoration: none; padding: 14px 35px; border-radius: 50px; font-weight: bold; font-size: 15px;'>إعادة تعيين كلمة المرور</a>
                            
                            <p style='margin-top: 40px; font-size: 12px; color: #A0AEC0; text-align: center; border-top: 1px solid #EBF0EB; padding-top: 20px; line-height: 1.6;'>
                                إذا لم تقومي بهذا الطلب، يمكنكِ تجاهل هذه الرسالة بأمان، ولن يتم تغيير كلمة المرور الخاصة بك.
                            </p>
                        </td>
                    </tr>

                    <!-- الفوتر (Footer) -->
                    <tr>
                        <td align='center' style='background-color: #FBF9F5; padding: 20px; font-size: 12px; color: #718096; border-top: 1px solid #EBF0EB;'>
                            © 2026 شذى للمنتجات الطبيعية. جميع الحقوق محفوظة.
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

                // 3. إرسال الإيميل بالقالب الجديد
                await _emailSender.SendEmailAsync(
                    Input.Email,
                    "استعادة كلمة المرور - متجر شذى 🌿",
                    emailBody);

                return RedirectToPage("./ForgotPasswordConfirmation");


            }

            return Page();
        }
    }
}
