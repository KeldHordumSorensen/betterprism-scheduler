using FluentMigrator;

namespace Odk.Scheduler.Migrations.Migrations
{
    [Migration(18)]
    public class AddPriorityToSessions : Migration
    {
        private const string TableName = "scheduler_Sessions";

        public override void Up()
        {
            Alter.Table(TableName).AddColumn("Priority").AsInt32().NotNullable().WithDefaultValue(0);
        }

        public override void Down()
        {
            Delete.Column("Priority").FromTable(TableName);
        }
    }
}