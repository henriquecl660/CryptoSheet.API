using CryptoSheet.Infrastructure.Migrations;
using CryptoSheet.Infrastructure.Migrations.Versions;
using FluentMigrator;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CryptoSheet.Infrastructure.Migrations.Versions
{
    [FluentMigrator.Migration(DatabaseVersions.TABLE_USER, "Create table to save the user's information")]
    public class Version000001 : VersionBase
    {
        public override void Up()
        {
            CreateTable("Users")
                .WithColumn("UserIdentifier").AsGuid().NotNullable()
                .WithColumn("Name").AsString(255).NotNullable()
                .WithColumn("Password").AsString(2000).NotNullable()
                .WithColumn("BirthDate").AsDateTime().NotNullable();
                
        }
    }
}
