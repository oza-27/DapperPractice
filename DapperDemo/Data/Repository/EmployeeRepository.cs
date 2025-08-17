using Dapper;
using DapperDemo.Models;
using DapperDemo.Models.DTOs;
using Npgsql;
using System.Data;

namespace DapperDemo.Data.Repository
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            // Ensure the configuration is not null and the connection string is retrieved safely
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        private NpgsqlConnection GetConnection()
        {
            // Ensure the connection string is not null or empty
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Connection string is not set.");
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<IEnumerable<Employees>> GetAllEmployeesAsync()
        {
            using var connection = GetConnection();
            await connection.OpenAsync();
            return await connection.QueryAsync<Employees>("SELECT * FROM Employees");
        }

        public async Task<Employees?> GetEmployeeByIdAsync(int id)
        {
            using var connection = GetConnection();
            return await connection.QueryFirstOrDefaultAsync<Employees>(
               "SELECT * FROM Employees WHERE Id=@Id", new { Id = id });
        }

        public async Task<int> Add(Employees employees)
        {
            using var connection = GetConnection();
            var sql = "INSERT INTO Employees (Name, Position, Salary) VALUES (@Name, @Position, @Salary) RETURNING Id";
            return await connection.ExecuteScalarAsync<int>(sql, employees);
        }

        public async Task<int> Update(Employees employees)
        {
            using var connection = GetConnection();
            var sql = "UPDATE Employees SET Name = @Name, Position = @Position, Salary = @Salary WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, employees);
        }

        public async Task<IEnumerable<EmployeeDetailsDTO>> GetEmployeeDetails()
        {
            using var connection = GetConnection();
            var sql = @"
    SELECT e.id, e.name, e.position, e.salary, d.name AS DepartmentName
    FROM employees e
    INNER JOIN departments d ON e.departmentid = d.id";

            return await connection.QueryAsync<EmployeeDetailsDTO>(sql);
        }

        public async Task<bool> AddEmployeeAndUpdateDepartment(Employees employees, string updtDept)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                // 1. Insert the employee
                var insertSql = "INSERT INTO Employees (Name, Position, Salary) VALUES (@Name, @Position, @Salary) RETURNING Id";

                var newEmployeeId = await connection.ExecuteScalarAsync<int>(
                    insertSql,
                    employees,
                    transaction
                );

                // 2. Update the department
                var updateSql = "UPDATE Departments SET Name = @DepartmentName WHERE Id = @Id";

                await connection.ExecuteAsync(updateSql, new
                {
                    DepartmentName = updtDept,
                    DeptId = employees.DepartmentId
                },
                    transaction
                );

                // Commit the transaction
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                // Rollback the transaction in case of an error
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<IEnumerable<EmployeeDetailsDTO>> GetEmployeesByDepartment(int deptId)
        {
            using var connection = GetConnection();
            var employees = await connection.QueryAsync<EmployeeDetailsDTO>(
                "getemployeesbydepartment",
                new { deptId },
                commandType: CommandType.StoredProcedure
                );

            return employees;
        }
    }
}
