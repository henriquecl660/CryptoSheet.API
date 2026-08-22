using FluentMigrator;
using FluentMigrator.Builders.Create.Table;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Migrations.Versions
{
    public abstract class VersionBase : ForwardOnlyMigration
    {
        protected ICreateTableColumnOptionOrWithColumnSyntax CreateTable(string table)
        {
            return Create.Table(table)
                   .WithColumn("Id").AsInt64().PrimaryKey().Identity()
                   .WithColumn("CreatedOn").AsDateTime().NotNullable()
                   .WithColumn("UpdatedOn").AsDateTime()
                   .WithColumn("UpdatedBy").AsString();


        }
    }
}
