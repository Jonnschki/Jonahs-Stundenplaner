using Microsoft.Data.SqlClient;
using System.Data;

namespace Stundenplan_Generator
{
    internal class Sql
    {
        #region connection variables
        public static string connServer = @"(localdb)\MSSQLLocalDB"; //@ is to not have to use two backslash
        public static string connDatabase = "Jonahs_Stundenplaner";

        //connection to our own database (used by the whole program)
        public static SqlConnection conn = new SqlConnection("Server=" + connServer + ";Integrated Security=true;Database=" + connDatabase);
        #endregion

        #region tables
        //every table gets only created if it does not exist yet (object_id is null)
        //order is important because of the ids and keys
        static string[] createTableCommands =
        {
            @"if object_id('Fächer') is null
              create table Fächer (
                  ID int identity(1,1) primary key,
                  FächerKürzel nvarchar(10) not null,
                  FächerName nvarchar(100) not null
              );",

            @"if object_id('Lehrer') is null
              create table Lehrer (
                  ID int identity(1,1) primary key,
                  LehrerKürzel nvarchar(10) not null,
                  LehrerVorname nvarchar(50) not null,
                  LehrerNachname nvarchar(50) not null,
                  Arbeitsstunden int not null default 22,  -- max. hours per week
                  Feierabend int not null default 10       -- last lesson of the day the teacher can teach
              );",

            @"if object_id('LehrerFächer') is null
              create table LehrerFächer (
                  ID int identity(1,1) primary key,
                  LehrerID int not null foreign key references Lehrer(ID),
                  FachID int not null foreign key references Fächer(ID)
              );",

            @"if object_id('Räume') is null
              create table Räume (
                  ID int identity(1,1) primary key,
                  RaumName nvarchar(20) not null,
                  Kapazität int not null
              );",

            @"if object_id('RäumeFächer') is null
              create table RäumeFächer (
                  ID int identity(1,1) primary key,
                  RaumID int not null foreign key references Räume(ID),
                  FachID int not null foreign key references Fächer(ID)
              );",

            @"if object_id('Klassen') is null
              create table Klassen (
                  ID int identity(1,1) primary key,
                  KlassenName nvarchar(20) not null
              );",

            @"if object_id('Schüler') is null
              create table Schüler (
                  ID int identity(1,1) primary key,
                  SchülerVorname nvarchar(50) not null,
                  SchülerNachname nvarchar(50) not null,
                  KlasseID int null foreign key references Klassen(ID)
              );",

            @"if object_id('SchülerFächer') is null
              create table SchülerFächer (
                  ID int identity(1,1) primary key,
                  SchülerID int not null foreign key references Schüler(ID),
                  FachID int not null foreign key references Fächer(ID)
              );",

            //which teacher teaches which class which subject in which room, and how many hours per week
            @"if object_id('Unterricht') is null
              create table Unterricht (
                  ID int identity(1,1) primary key,
                  KlasseID int not null foreign key references Klassen(ID),
                  FachID int not null foreign key references Fächer(ID),
                  LehrerID int not null foreign key references Lehrer(ID),
                  RaumID int null foreign key references Räume(ID),  -- null = algorithm picks a room
                  Wochenstunden int not null
              );",

            //the generated timetables; the unique constraints make sure that the database itself
            //never allows a double booked room, teacher or class
            @"if object_id('Stundenpläne') is null
              create table Stundenpläne (
                  ID int identity(1,1) primary key,
                  KlasseID int not null foreign key references Klassen(ID),
                  FachID int not null foreign key references Fächer(ID),
                  LehrerID int not null foreign key references Lehrer(ID),
                  RaumID int not null foreign key references Räume(ID),
                  Wochentag int not null check (Wochentag between 1 and 5),  -- 1 = Monday ... 5 = Friday
                  Stunde int not null check (Stunde between 1 and 12),
                  constraint UQ_Klasse unique (Wochentag, Stunde, KlasseID),
                  constraint UQ_Lehrer unique (Wochentag, Stunde, LehrerID),
                  constraint UQ_Raum unique (Wochentag, Stunde, RaumID)
              );"
        };
        #endregion

        #region database check
        //checks if the database exists, creates it (and all tables) if not
        public static bool databaseCheck()
        {
            //connect to master, because our own database might not exist yet
            SqlConnection masterConn = new SqlConnection("Server=" + connServer + ";Integrated Security=true;Database=master");
            SqlCommand com = new SqlCommand("", masterConn);

            try
            {
                masterConn.Open();

                com.CommandText = "select count(*) from sys.databases where name = '" + connDatabase + "';";
                int count = (int)com.ExecuteScalar();

                if (count == 0)
                {
                    com.CommandText = "create database " + connDatabase + ";";
                    com.ExecuteNonQuery();
                }

                masterConn.Close();

                createTables();
                insertSampleData();
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SqlException catched: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("InvalidOperationException catched: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                masterConn.Close();
                conn.Close();
            }
            return false;
        }

        //creates every table that is missing
        static void createTables()
        {
            SqlCommand com = new SqlCommand("", conn);
            conn.Open();

            foreach (string command in createTableCommands)
            {
                com.CommandText = command;
                com.ExecuteNonQuery();
            }

            conn.Close();
        }

        //puts some data into the database
        static void insertSampleData()
        {
            SqlCommand com = new SqlCommand("select count(*) from Fächer;", conn);
            conn.Open();

            if ((int)com.ExecuteScalar() == 0)
            {
                com.CommandText =
                    @"insert into Fächer (FächerKürzel, FächerName) values
                        ('APR', 'Angewandtes Programmieren'), ('D', 'Deutsch'), ('M', 'Mathematik'),
                        ('NW', 'Naturwissenschaften'), ('E', 'Englisch');

                      insert into Lehrer (LehrerKürzel, LehrerVorname, LehrerNachname) values
                        ('KUEF', 'Fabian', N'Küppers'), ('STHP', 'Hans-Peter', 'Steiner'), ('BUCS', 'Sebastian', 'Buchmayr'),
                        ('WATA', 'Andrea', 'Watzl'), ('KOGN', 'Nikolas', 'Kogler');

                      insert into Räume (RaumName, Kapazität) values
                        ('R116', 20), ('R112', 25), ('R118', 30), ('R121', 23), ('R113', 26);

                      insert into Schüler (SchülerVorname, SchülerNachname) values
                        ('Jonah', N'Hüttenberger'), ('Milan', 'Dosa'), ('Nicholas', 'Aigner'), ('Noel', 'Kullnig'),
                        ('Laurenz', 'Pernhofer'), ('Erik', 'Staffner'), ('Raphael', 'Fabi'), ('Leo', 'Oberhauser'),
                        ('Magnus', 'Holaus'), ('Denis', 'Kezel');";
                com.ExecuteNonQuery();
            }

            conn.Close();
        }
        #endregion

        #region helpers
        //for insert update and delete -> returns the number of changed rows
        public static void executeCommand(string commandText)
        {
            SqlCommand com = new SqlCommand(commandText, conn);

            try
            {
                conn.Open();
                com.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        //for select -> returns a DataTable so it can be shown in DataGridView
        public static DataTable getTable(string commandText)
        {
            SqlDataAdapter adapter = new SqlDataAdapter(commandText, conn);
            DataTable table = new DataTable();
            adapter.Fill(table); //opens and closes the connection by itself
            return table;
        }
        #endregion
    }
}
