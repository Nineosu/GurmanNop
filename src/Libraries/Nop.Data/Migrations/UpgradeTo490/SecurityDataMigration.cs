using FluentMigrator;
using LinqToDB;
using Nop.Core.Domain.Messages;
using Nop.Data.Migrations;

namespace Nop.Data.Migrations.UpgradeTo490;

/// <summary>
/// Adds message templates used to notify customers about security-sensitive account changes
/// </summary>
[NopUpdateMigration("2026-12-07 00:00:00", "4.90", UpdateMigrationType.Data)]
public class SecurityDataMigration : Migration
{
    private readonly INopDataProvider _dataProvider;

    public SecurityDataMigration(INopDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        var messageTemplateTable = _dataProvider.GetTable<MessageTemplate>();

        if (!messageTemplateTable.Any(template =>
                string.Compare(template.Name, MessageTemplateSystemNames.CUSTOMER_PASSWORD_CHANGED_NOTIFICATION, StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault();
            if (eaGeneral is not null)
            {
                _dataProvider.InsertEntity(new MessageTemplate
                {
                    Name = MessageTemplateSystemNames.CUSTOMER_PASSWORD_CHANGED_NOTIFICATION,
                    Subject = "%Store.Name%. Password changed",
                    Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Hello %Customer.FullName%!{Environment.NewLine}<br />{Environment.NewLine}The password for your account was changed.{Environment.NewLine}<br />{Environment.NewLine}If you did not change it, please contact us immediately at <a href=\"mailto:%Store.Email%\">%Store.Email%</a>.{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Store.Name%{Environment.NewLine}</p>{Environment.NewLine}",
                    IsActive = true,
                    EmailAccountId = eaGeneral.Id
                });
            }
        }

        if (!messageTemplateTable.Any(template =>
                string.Compare(template.Name, MessageTemplateSystemNames.CUSTOMER_EMAIL_CHANGED_NOTIFICATION, StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var eaGeneral = _dataProvider.GetTable<EmailAccount>().FirstOrDefault();
            if (eaGeneral is not null)
            {
                _dataProvider.InsertEntity(new MessageTemplate
                {
                    Name = MessageTemplateSystemNames.CUSTOMER_EMAIL_CHANGED_NOTIFICATION,
                    Subject = "%Store.Name%. Email address change requested",
                    Body = $"<p>{Environment.NewLine}<a href=\"%Store.URL%\">%Store.Name%</a>{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}Hello %Customer.FullName%!{Environment.NewLine}<br />{Environment.NewLine}A request was made to change the email address of your account to %Customer.NewEmail%.{Environment.NewLine}<br />{Environment.NewLine}If you did not request it, please contact us immediately at <a href=\"mailto:%Store.Email%\">%Store.Email%</a>.{Environment.NewLine}<br />{Environment.NewLine}<br />{Environment.NewLine}%Store.Name%{Environment.NewLine}</p>{Environment.NewLine}",
                    IsActive = true,
                    EmailAccountId = eaGeneral.Id
                });
            }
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
