using FluentMigrator;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Security;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Configuration;

namespace Nop.Web.Framework.Migrations.UpgradeTo490;

/// <summary>
/// Applies secure defaults for the customer account and authentication settings
/// </summary>
[NopUpdateMigration("2026-12-07 00:00:00", "4.90", UpdateMigrationType.Settings)]
public class SecuritySettingsMigration : MigrationBase
{
    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        //do not use DI, because it produces exception on the installation process
        var settingService = EngineContext.Current.Resolve<ISettingService>();

        UpgradePasswordPolicy(settingService);
        UpgradeCaptchaSettings(settingService);
    }

    /// <summary>
    /// Applies the password policy, lockout and session invalidation defaults
    /// </summary>
    /// <param name="settingService">Setting service</param>
    protected virtual void UpgradePasswordPolicy(ISettingService settingService)
    {
        var customerSettings = settingService.LoadSetting<CustomerSettings>();

        //a too short password can be brute-forced even with a lockout policy
        if (customerSettings.PasswordMinLength < 10)
        {
            customerSettings.PasswordMinLength = 10;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordMinLength);
        }

        if (!customerSettings.PasswordRequireDigit)
        {
            customerSettings.PasswordRequireDigit = true;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordRequireDigit);
        }

        if (!customerSettings.PasswordRequireLowercase)
        {
            customerSettings.PasswordRequireLowercase = true;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordRequireLowercase);
        }

        if (!customerSettings.PasswordRequireUppercase)
        {
            customerSettings.PasswordRequireUppercase = true;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordRequireUppercase);
        }

        if (!customerSettings.PasswordRequireNonAlphanumeric)
        {
            customerSettings.PasswordRequireNonAlphanumeric = true;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordRequireNonAlphanumeric);
        }

        //without a lockout policy passwords can be brute-forced without any limit
        if (customerSettings.FailedPasswordAllowedAttempts <= 0)
        {
            customerSettings.FailedPasswordAllowedAttempts = 5;
            settingService.SaveSetting(customerSettings, settings => settings.FailedPasswordAllowedAttempts);
        }

        //other active sessions must be invalidated after a password change
        if (!customerSettings.RequiredReLoginAfterPasswordChange)
        {
            customerSettings.RequiredReLoginAfterPasswordChange = true;
            settingService.SaveSetting(customerSettings, settings => settings.RequiredReLoginAfterPasswordChange);
        }

        //a recovery link must not live for a week and must never be permanent
        if (customerSettings.PasswordRecoveryLinkDaysValid <= 0 || customerSettings.PasswordRecoveryLinkDaysValid > 1)
        {
            customerSettings.PasswordRecoveryLinkDaysValid = 1;
            settingService.SaveSetting(customerSettings, settings => settings.PasswordRecoveryLinkDaysValid);
        }
    }

    /// <summary>
    /// Enables the CAPTCHA display flags; CAPTCHA itself is enabled only when the keys are configured
    /// </summary>
    /// <param name="settingService">Setting service</param>
    protected virtual void UpgradeCaptchaSettings(ISettingService settingService)
    {
        var captchaSettings = settingService.LoadSetting<CaptchaSettings>();

        if (!captchaSettings.ShowOnLoginPage)
        {
            captchaSettings.ShowOnLoginPage = true;
            settingService.SaveSetting(captchaSettings, settings => settings.ShowOnLoginPage);
        }

        if (!captchaSettings.ShowOnForgotPasswordPage)
        {
            captchaSettings.ShowOnForgotPasswordPage = true;
            settingService.SaveSetting(captchaSettings, settings => settings.ShowOnForgotPasswordPage);
        }

        if (!captchaSettings.ShowOnRegistrationPage)
        {
            captchaSettings.ShowOnRegistrationPage = true;
            settingService.SaveSetting(captchaSettings, settings => settings.ShowOnRegistrationPage);
        }

        //enabling CAPTCHA without configured keys would make the login and registration pages unusable
        if (!captchaSettings.Enabled
            && !string.IsNullOrEmpty(captchaSettings.ReCaptchaPublicKey)
            && !string.IsNullOrEmpty(captchaSettings.ReCaptchaPrivateKey))
        {
            captchaSettings.Enabled = true;
            settingService.SaveSetting(captchaSettings, settings => settings.Enabled);
        }
    }

    /// <summary>
    /// Collect the DOWN migration expressions
    /// </summary>
    public override void Down()
    {
        //nothing to revert
    }
}
