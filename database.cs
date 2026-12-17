using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;

namespace ResponsiJunproAL
{
    public class Database
    {
        private readonly string _connString = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi_536741";

        public List<Project> GetProjects()
        {
            List<Project> list = new List<Project>();
            using (NpgsqlConnection conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM project_select()", conn))
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Project
                        {
                            IdProject = dr.GetInt32(0),
                            ProjectName = dr.GetString(1),
                            Client = dr.GetString(2),
                            Budget = dr.GetDecimal(3)
                        });
                    }
                }
            }
            return list;
        }

        public List<Developer> GetDevelopers()
        {
            List<Developer> list = new List<Developer>();
            using (NpgsqlConnection conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn))
                using (NpgsqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(Developer.Create(
                            dr.GetInt32(0),
                            dr.GetInt32(1),
                            dr.GetString(2),
                            dr.GetString(3),
                            dr.GetString(4),
                            dr.GetInt32(5),
                            dr.GetInt32(6)
                        ));
                    }
                }
            }
            return list;
        }

        public int InsertDeveloper(int idProject, string devName, string status, int features, int bugs)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT dev_insert(@p1, @p2, @p3, @p4, @p5)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", idProject);
                    cmd.Parameters.AddWithValue("p2", devName);
                    cmd.Parameters.AddWithValue("p3", status);
                    cmd.Parameters.AddWithValue("p4", features);
                    cmd.Parameters.AddWithValue("p5", bugs);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int UpdateDeveloper(int idDev, int idProject, string devName, string status, int features, int bugs)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT dev_update(@p1, @p2, @p3, @p4, @p5, @p6)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", idDev);
                    cmd.Parameters.AddWithValue("p2", idProject);
                    cmd.Parameters.AddWithValue("p3", devName);
                    cmd.Parameters.AddWithValue("p4", status);
                    cmd.Parameters.AddWithValue("p5", features);
                    cmd.Parameters.AddWithValue("p6", bugs);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int DeleteDeveloper(int idDev)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT dev_delete(@p1)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", idDev);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}