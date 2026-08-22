using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Migrations.Versions
{

    [FluentMigrator.Migration(DatabaseVersions.TABLE_REFRESH_TOKEN, "Create table to save the refresh token")]

    public class Version000002 : VersionBase
    {
        public override void Up()
        {
            CreateTable("RefreshTokens")
                .WithColumn("Value").AsString().NotNullable()
                .WithColumn("UserId").AsInt64().NotNullable().ForeignKey("FK_RefreshTokens_User_Id", "Users", "Id");
        }
    }
}
