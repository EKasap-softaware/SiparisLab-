// src/SiparisLab.Infrastructure/Kimlik/TurkceKimlikHatalari.cs
using Microsoft.AspNetCore.Identity;

namespace SiparisLab.Infrastructure;

// Identity'nin hata mesajları varsayılan olarak İngilizce ("Passwords must have at least one digit").
// IdentityErrorDescriber'ı ezerek kayıt formunda Türkçe mesaj gösteriyoruz.
public class TurkceKimlikHatalari : IdentityErrorDescriber
{
    public override IdentityError DefaultError()
        => new() { Code = nameof(DefaultError), Description = "Beklenmeyen bir hata oluştu." };

    public override IdentityError DuplicateEmail(string email)
        => new() { Code = nameof(DuplicateEmail), Description = $"{email} adresiyle kayıtlı bir hesap zaten var." };

    public override IdentityError DuplicateUserName(string userName)
        => new() { Code = nameof(DuplicateUserName), Description = $"{userName} adresiyle kayıtlı bir hesap zaten var." };

    public override IdentityError InvalidEmail(string? email)
        => new() { Code = nameof(InvalidEmail), Description = "Geçerli bir e-posta adresi yaz." };

    public override IdentityError InvalidUserName(string? userName)
        => new() { Code = nameof(InvalidUserName), Description = "Geçerli bir e-posta adresi yaz." };

    public override IdentityError PasswordTooShort(int length)
        => new() { Code = nameof(PasswordTooShort), Description = $"Şifre en az {length} karakter olmalı." };

    public override IdentityError PasswordRequiresDigit()
        => new() { Code = nameof(PasswordRequiresDigit), Description = "Şifrede en az bir rakam olmalı." };

    public override IdentityError PasswordRequiresLower()
        => new() { Code = nameof(PasswordRequiresLower), Description = "Şifrede en az bir küçük harf olmalı." };

    public override IdentityError PasswordRequiresUpper()
        => new() { Code = nameof(PasswordRequiresUpper), Description = "Şifrede en az bir büyük harf olmalı." };

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Şifrede en az bir özel karakter (!, ?, * gibi) olmalı." };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        => new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"Şifrede en az {uniqueChars} farklı karakter olmalı." };
}
