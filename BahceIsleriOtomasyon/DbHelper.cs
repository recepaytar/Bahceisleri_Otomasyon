    using System;
    using System.Data;
    using Microsoft.Data.SqlClient;

    namespace BahceIsleriOtomasyon
    {
        public class DbHelper
        {
        
            public static string ConnectionString = @"Data Source=.;Initial Catalog=Bahçeişlerii;Integrated Security=True;TrustServerCertificate=True;";

            public static SqlConnection BaglantiGetir()
            {
                return new SqlConnection(ConnectionString);
            }

            public static DataTable VeriGetir(string sorgu, SqlParameter[] parametreler = null)
            {
                using (SqlConnection conn = BaglantiGetir())
                {
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        if (parametreler != null)
                            cmd.Parameters.AddRange(parametreler);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }