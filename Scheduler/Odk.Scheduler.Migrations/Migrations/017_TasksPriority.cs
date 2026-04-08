using FluentMigrator;

namespace Odk.Scheduler.Migrations.Migrations
{
    [Migration(17)]
    public class AddPriorityAndCommentToTasks : Migration
    {
        private const string TableName = "scheduler_Tasks";

        public override void Up()
        {
            Alter.Table(TableName).AddColumn("Comment").AsString().NotNullable().WithDefaultValue("");
            Alter.Table(TableName).AddColumn("Priority").AsInt32().NotNullable().WithDefaultValue(0);
        }

        public override void Down()
        {
            Delete.Column("Priority").FromTable(TableName);
            Delete.Column("Comment").FromTable(TableName);
        }
    }
}