using System.Data;

namespace Stundenplan_Generator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btn_checkConn_Click(object sender, EventArgs e)
        {
            if (Sql.databaseCheck() == false)
            {
                return;
            }

            DataTable tables = Sql.getTable("select name from sys.tables order by name;");
            string text = "Database '" + Sql.connDatabase + "' is ready.\n\n";

            foreach (DataRow row in tables.Rows)
            {
                string name = row[0].ToString() + "";
                DataTable count = Sql.getTable("select count(*) from [" + name + "];");
                text += name + ": " + count.Rows[0][0] + " rows\n";
            }

            MessageBox.Show(text);
        }
    }
}
