using ManejoPresupuesto.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace ManejoPresupuesto.Servicios
{
    public interface IRepositorioCuentas
    {
        Task Actualizar(CuentaCreacionViewModel cuenta);
        Task Borrar(int id);
        Task<IEnumerable<Cuenta>> Buscar(int usuarioId);
        Task Crear(Cuenta cuenta);
        Task<Cuenta> ObtenerPorId(int id, int usuarioId);
    }
    public class RepositorioCuentas: IRepositorioCuentas
    {
        private readonly string connectionString; // Como funcionan los private read only?, si ya esta para extraer pq se declara?

        public RepositorioCuentas(IConfiguration configuration) // inyectamos IConf para extraer connectionString
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(Cuenta cuenta)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>( // sin el int lo hace dinámico
                @"INSERT INTO Cuentas (Nombre, TipoCuentaId, Descripcion, Balance)
                VALUES (@Nombre, @TipoCuentaId, @Descripcion, @Balance);
                SELECT SCOPE_IDENTITY();", cuenta);
            // SCOPE_IDENTITY para obtener el valor de la cuenta que fue creada?

            cuenta.Id = id; // pq se necsita?
        }
    
        public async Task<IEnumerable<Cuenta>> Buscar(int usuarioId) // usuario id como parámetro como funciona?
        { // por que debemos pasar TipoCuenta al modelo cuenta?, que diferencia hay con el tipocuenta de la bd donde aparece el nombre de?
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Cuenta>(  // Mapea cuenta
                @"SELECT Cuentas.Id, Cuentas.Nombre, Balance, tc.Nombre AS TipoCuenta
                FROM Cuentas
                INNER JOIN TiposCuentas tc
                ON tc.Id = Cuentas.TipoCuentaId
                WHERE tc.UsuarioId = @UsuarioId
                ORDER BY tc.Orden", new { usuarioId }); // new => objeto anónimo? pq se llama así?
        }

        public async Task<Cuenta> ObtenerPorId(int id, int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Cuenta>(
                @"SELECT Cuentas.Id, Cuentas.Nombre, Balance, Descripcion, TipoCuentaId
                FROM Cuentas
                INNER JOIN TiposCuentas tc
                ON tc.Id = Cuentas.TipoCuentaId
                WHERE tc.UsuarioId = @UsuarioId AND Cuentas.Id = @Id", new { id, usuarioId });
        }

        // como funciona el execute cuando no queremos retornar nada?, es su unicaa funcionalidad
        public async Task Actualizar(CuentaCreacionViewModel cuenta)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(
                @"UPDATE Cuentas
                SET Nombre = @Nombre, Balance = @Balance, Descripcion = @Descripcion, TipoCuentaId = @TipoCuentaId
                WHERE Id = @Id;", cuenta);
        }

        public async Task Borrar(int id) // push a interface
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("DELETE Cuentas WHERE Id = @Id", new { id });
        }
    }
}