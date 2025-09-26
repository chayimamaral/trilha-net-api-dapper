using Microsoft.AspNetCore.Mvc;
using Dapper;
using Npgsql;
using TrilhaApiDesafio.Models;

namespace TrilhaApiDesafio.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly string _connectionString;

        public TarefaController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PostgreSqlConnection");
        }

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            await using var connection = GetConnection();
            var tarefa = await connection.QueryFirstOrDefaultAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE Id = @Id", new { Id = id });

            if (tarefa == null) return NotFound();
            return Ok(tarefa);
        }

        [HttpGet("ObterTodos")]
        public async Task<IActionResult> ObterTodos()
        {
            await using var connection = GetConnection();
            var tarefas = await connection.QueryAsync<Tarefa>("SELECT * FROM Tarefas");
            return Ok(tarefas);
        }

        [HttpGet("ObterPorTitulo")]
        public async Task<IActionResult> ObterPorTitulo(string titulo)
        {
            await using var connection = GetConnection();
            var tarefas = await connection.QueryAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE Titulo ILIKE @Titulo", new { Titulo = $"%{titulo}%" });
            return Ok(tarefas);
        }

        [HttpGet("ObterPorData")]
        public async Task<IActionResult> ObterPorData(DateTime data)
        {
            await using var connection = GetConnection();
            var tarefas = await connection.QueryAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE CAST(Data AS DATE) = @Data", new { Data = data.Date });
            return Ok(tarefas);
        }

        [HttpGet("ObterPorStatus")]
        public async Task<IActionResult> ObterPorStatus(EnumStatusTarefa status)
        {
            await using var connection = GetConnection();
            var tarefas = await connection.QueryAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE Status = @Status", new { Status = status });
            return Ok(tarefas);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Tarefa tarefa)
        {
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            await using var connection = GetConnection();
            var sql = @"INSERT INTO Tarefas (Titulo, Descricao, Data, Status)
                        VALUES (@Titulo, @Descricao, @Data, @Status)
                        RETURNING Id";
            var id = await connection.ExecuteScalarAsync<int>(sql, tarefa);
            tarefa.Id = id;

            return CreatedAtAction(nameof(ObterPorId), new { id = tarefa.Id }, tarefa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Tarefa tarefa)
        {
            await using var connection = GetConnection();
            var tarefaBanco = await connection.QueryFirstOrDefaultAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE id = @Id", new { Id = id });

            if (tarefaBanco == null) return NotFound();
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            var sql = @"UPDATE Tarefas 
                        SET Titulo = @Titulo, Descricao = @Descricao, Data = @Data, Status = @Status
                        WHERE Id = @Id";
            await connection.ExecuteAsync(sql, new
            {
                Id = id,
                tarefa.Titulo,
                tarefa.Descricao,
                tarefa.Data,
                tarefa.Status
            });

            tarefa.Id = id;
            return Ok(tarefa);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            await using var connection = GetConnection();
            var tarefaBanco = await connection.QueryFirstOrDefaultAsync<Tarefa>(
                "SELECT * FROM Tarefas WHERE Id = @Id", new { Id = id });

            if (tarefaBanco == null) return NotFound();

            await connection.ExecuteAsync("DELETE FROM Tarefas WHERE Id = @Id", new { Id = id });
            return NoContent();
        }
    }
}
