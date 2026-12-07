using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace BoardGame_Store
{
    // Центральный класс для работы с БД. Все запросы параметризованы для защиты от SQL-инъекций
    public static class DatabaseHelper
    {
        // Открываем соединение
        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(DbConfig.BuildConnectionString());
            conn.Open();
            return conn;
        }

        // Выполнение SELECT-запроса (возвращает таблицу)
        public static DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Подставляем параметры, если они переданы
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, object> p in parameters)
                        {
                            cmd.Parameters.AddWithValue(p.Key, p.Value);
                        }
                    }

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // Выполнение INSERT/UPDATE/DELETE (возвращает количество строк)
        public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, object> p in parameters)
                        {
                            cmd.Parameters.AddWithValue(p.Key, p.Value);
                        }
                    }

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Выполнение запроса и получение первого значения (для COUNT, SUM и т.д.)
        public static object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            using (MySqlConnection conn = GetConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (KeyValuePair<string, object> p in parameters)
                        {
                            cmd.Parameters.AddWithValue(p.Key, p.Value);
                        }
                    }

                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}