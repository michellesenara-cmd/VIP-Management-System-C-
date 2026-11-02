using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELITEPASS_LOUNGE
{
    internal class Class1
    {
        public static SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Michelle Senara\OneDrive\Desktop\LAB PROJECT 2.2\ElitePass Lounge\ELITEPASS LOUNGE\Database1.mdf"";Integrated Security=True");
    }
}
