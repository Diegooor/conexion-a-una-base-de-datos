using System;
using System.Collections.Generic;
using Npgsql;
using Conexion_a_una_base_de_datos.Datos;

namespace Conexion_a_una_base_de_datos.Entidades
{
    public class EmpleadosRepositorio
    {
        private readonly ConexionDB _conexion;

        public EmpleadosRepositorio()
        {
            _conexion = ConexionDB.getInstancia();
        }

        public List<Empleados> ObtenerTodos()
        {
            var lista = new List<Empleados>();
            using var conn = _conexion.CrearConexion();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT idempleado, apellido, nombre, direccion, email FROM empleados;";
            try
            {
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Empleados
                    {
                        idempleado = reader.GetInt32(0),
                        apellido = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        nombre = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        direccion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
            return lista;
        }

        public Empleados? ObtenerPorId(int id)
        {
            Empleados? empleado = null;
            using var conn = _conexion.CrearConexion();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT idempleado, apellido, nombre, direccion, email FROM empleados WHERE idempleado = @id;";
            cmd.Parameters.AddWithValue("id", id);
            try
            {
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    empleado = new Empleados
                    {
                        idempleado = reader.GetInt32(0),
                        apellido = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        nombre = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        direccion = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }
            return empleado;
        }

        // Devuelve el id insertado (si falla devuelve 0)
        public int Insertar(Empleados empleado)
        {
            using var conn = _conexion.CrearConexion();
            using var cmd = conn.CreateCommand();

            // Si el objeto trae idempleado > 0, lo incluimos explícitamente en el INSERT.
            if (empleado.idempleado > 0)
            {
                cmd.CommandText = @"INSERT INTO empleados (idempleado, apellido, nombre, direccion, email)
                                    VALUES (@id, @apellido, @nombre, @direccion, @email)
                                    RETURNING idempleado;";
                cmd.Parameters.AddWithValue("id", empleado.idempleado);
            }
            else
            {
                cmd.CommandText = @"INSERT INTO empleados (apellido, nombre, direccion, email)
                                    VALUES (@apellido, @nombre, @direccion, @email)
                                    RETURNING idempleado;";
            }

            cmd.Parameters.AddWithValue("apellido", empleado.apellido ?? string.Empty);
            cmd.Parameters.AddWithValue("nombre", empleado.nombre ?? string.Empty);
            cmd.Parameters.AddWithValue("direccion", empleado.direccion ?? string.Empty);
            cmd.Parameters.AddWithValue("email", empleado.email ?? string.Empty);

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null && int.TryParse(result.ToString(), out var id) ? id : 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Actualizar(Empleados empleado)
        {
            using var conn = _conexion.CrearConexion();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE empleados
                                SET apellido = @apellido,
                                    nombre = @nombre,
                                    direccion = @direccion,
                                    email = @email
                                WHERE idempleado = @id;";
            cmd.Parameters.AddWithValue("apellido", empleado.apellido ?? string.Empty);
            cmd.Parameters.AddWithValue("nombre", empleado.nombre ?? string.Empty);
            cmd.Parameters.AddWithValue("direccion", empleado.direccion ?? string.Empty);
            cmd.Parameters.AddWithValue("email", empleado.email ?? string.Empty);
            cmd.Parameters.AddWithValue("id", empleado.idempleado);
            try
            {  
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Eliminar(int id)
        {
            using var conn = _conexion.CrearConexion();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM empleados WHERE idempleado = @id;";
            cmd.Parameters.AddWithValue("id", id);
            try
            {
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}