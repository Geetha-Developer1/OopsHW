using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsHW
{
    class Connection
    {
        string connection;
        SqlConnection con;
        public Connection(string constr)
        {
            connection = constr;
            con = new SqlConnection(connection);
        }
        public void OpenConnection()
        {
            try
            {
                con.Open();
                Console.WriteLine("Connection Opened Successfully");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void CloseConnection()
        {
            if(con.State==System.Data.ConnectionState.Open)
            {
                con.Close();
                Console.WriteLine("Connection Closed Successfully");
            }
        }
    }
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    string cnst= "Server=.;Initial Catalog=MyDB;Integrated Security=true;";
        //    Connection conobj = new Connection(cnst);
        //    conobj.OpenConnection();
        //    conobj.CloseConnection();
        //}
    }
}
