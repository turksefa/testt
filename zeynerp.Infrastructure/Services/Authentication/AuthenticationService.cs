using System.Net;
using Microsoft.AspNetCore.Identity;
using zeynerp.Application.Common.Interfaces;
using zeynerp.Application.Common.Models;
using zeynerp.Application.DTOs.Authentication;
using zeynerp.Domain.Entities.Identity;

namespace zeynerp.Infrastructure.Services.Authentication
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AuthenticationService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<Result> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return Result.Failure("Bu e-posta adresi sistemde kayıtlı değil.");

            if (user.EmailConfirmed == false)
                return Result.Failure("E-posta adresinize gönderilen aktivasyon bağlantısına tıklayarak hesabınızı aktifleştirin.");

            var result = await _signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, false, false);
            if (!result.Succeeded)
                return Result.Failure("Geçersiz e-posta veya şifre.");

            return Result.Success();
        }

        public async Task<Result> RegisterAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.Email,
                Email = registerDto.Email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
                return Result.Failure(result.Errors.Select(e => e.Description).ToList());

            var emailConfirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(emailConfirmationToken);
            var confirmationLink = $"https://zeynerp.com/Authentication/ConfirmEmail?userId={user.Id}&token={encodedToken}";

            var emailSent = await _emailService.SendEmailConfirmationAsync(user.Email, $"{user.FirstName}", confirmationLink);
            if (!emailSent)
            {
                await _userManager.DeleteAsync(user);
                return Result.Failure("Kayıt işlemi tamamlanamadı. Lütfen tekrar deneyin.");
            }

            return Result.Success();
        }

        public async Task LogoutAsync() => await _signInManager.SignOutAsync();     

        public async Task<Result<bool>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result<bool>.Failure("Aktivasyon bağlantısı geçersiz veya bozulmuş.");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return Result<bool>.Failure("Aktivasyon bağlantısı geçersiz veya bozulmuş.");

            return Result<bool>.Success();
        }   

        public Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            throw new NotImplementedException();
        }
    }
}