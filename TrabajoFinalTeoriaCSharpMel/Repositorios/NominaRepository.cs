using NominaConsole.Interfaces;
using NominaConsole.Models;
using NominaConsole.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace NominaConsole.Repositories
{
    public class NominaRepository : IRepository<Nomina>
    {
        public int Add(Nomina n)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Nominas
                                    (EmpleadoId, Mes, Anio, SalarioBruto, AFP, ARS, ISR, SalarioNeto, FechaRegistro)
                                    VALUES
                                    (@empId, @mes, @anio, @bruto, @afp, @ars, @isr, @neto, @fecha);
                                    SELECT SCOPE_IDENTITY();";

                cmd.Parameters.AddWithValue("@empId", n.EmpleadoId);
                cmd.Parameters.AddWithValue("@mes", n.Mes);
                cmd.Parameters.AddWithValue("@anio", n.Anio);
                cmd.Parameters.AddWithValue("@bruto", n.SalarioBruto);
                cmd.Parameters.AddWithValue("@afp", n.AFP);
                cmd.Parameters.AddWithValue("@ars", n.ARS);
                cmd.Parameters.AddWithValue("@isr", n.ISR);
                cmd.Parameters.AddWithValue("@neto", n.SalarioNeto);
                cmd.Parameters.AddWithValue("@fecha", n.FechaRegistro);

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
                cmd.CommandText = "DELETE FROM Nominas WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public IEnumerable<Nomina> GetAll()
        {
            var list = new List<Nomina>();

            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"SELECT Id, EmpleadoId, Mes, Anio, SalarioBruto, AFP, ARS, ISR, SalarioNeto, FechaRegistro
                                    FROM Nominas
                                    ORDER BY Anio DESC, Mes DESC";

                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Nomina
                        {
                            Id = r.GetInt32(0),
                            EmpleadoId = r.GetInt32(1),
                            Mes = r.GetInt32(2),
                            Anio = r.GetInt32(3),
                            SalarioBruto = r.GetDecimal(4),
                            AFP = r.GetDecimal(5),
                            ARS = r.GetDecimal(6),
                            ISR = r.GetDecimal(7),
                            SalarioNeto = r.GetDecimal(8),
                            FechaRegistro = r.GetDateTime(9)
                        });
                    }
                }
            }

            return list;
        }

        public Nomina GetById(int id)
        {
            using (var cn = Database.GetConnection())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"SELECT Id, EmpleadoId, Mes, Anio, SalarioBruto, AFP, ARS, ISR, SalarioNeto, FechaRegistro
                                    FROM Nominas
                                    WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Nomina
                        {
                            Id = r.GetInt32(0),
                            EmpleadoId = r.GetInt32(1),
                            Mes = r.GetInt32(2),
                            Anio = r.GetInt32(3),
                            SalarioBruto = r.GetDecimal(4),
                            AFP = r.GetDecimal(5),
                            ARS = r.GetDecimal(6),
                            ISR = r.GetDecimal(7),
                            SalarioNeto = r.GetDecimal(8),
                            FechaRegistro = r.GetDateTime(9)
                        };
                    }
                }
            }

            return null;
        }

        public bool Update(Nomina n)
        {
            throw new NotImplementedException("No se requiere actualizar nóminas para este proyecto.");
        }
    }
}


