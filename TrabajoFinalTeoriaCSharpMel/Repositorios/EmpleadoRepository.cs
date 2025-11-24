using NominaConsole.Data;
using NominaConsole.Interfaces;
using NominaConsole.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace NominaConsole.Repositories
{
    public class EmpleadoRepository : IRepository<Empleado>
    {
        public int Add(Empleado e)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Empleados (Codigo, Nombre, Departamento, SalarioBase)
                                    VALUES (@codigo, @nombre, @depto, @salario);
                                    SELECT SCOPE_IDENTITY();";

                cmd.Parameters.AddWithValue("@codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@depto", (object)e.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@salario", e.SalarioBase);

                cn.Open();
                var id = cmd.ExecuteScalar();
                return id != null ? Convert.ToInt32(id) : 0;
            }
        }

        public bool Delete(int id)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Empleados WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public IEnumerable<Empleado> GetAll()
        {
            var list = new List<Empleado>();

            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Codigo, Nombre, Departamento, SalarioBase FROM Empleados ORDER BY Nombre";
                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Empleado
                        {
                            Id = r.GetInt32(0),
                            Codigo = r.GetString(1),
                            Nombre = r.GetString(2),
                            Departamento = r.IsDBNull(3) ? null : r.GetString(3),
                            SalarioBase = r.GetDecimal(4)
                        });
                    }
                }
            }

            return list;
        }

        public Empleado GetById(int id)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Codigo, Nombre, Departamento, SalarioBase FROM Empleados WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Empleado
                        {
                            Id = r.GetInt32(0),
                            Codigo = r.GetString(1),
                            Nombre = r.GetString(2),
                            Departamento = r.IsDBNull(3) ? null : r.GetString(3),
                            SalarioBase = r.GetDecimal(4)
                        };
                    }
                }
            }

            return null;
        }

        public bool Update(Empleado e)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"UPDATE Empleados
                                    SET Codigo = @codigo,
                                        Nombre = @nombre,
                                        Departamento = @depto,
                                        SalarioBase = @salario
                                    WHERE Id = @id";

                cmd.Parameters.AddWithValue("@codigo", e.Codigo);
                cmd.Parameters.AddWithValue("@nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@depto", (object)e.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@salario", e.SalarioBase);
                cmd.Parameters.AddWithValue("@id", e.Id);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
