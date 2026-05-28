using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebAPI_GoogleKeep.Context.DBObjects.Tables;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebAPI_GoogleKeep.Context.DbConfigurations;

public partial class GoogleKeepContext : DbContext
{
    public GoogleKeepContext()
    {
    }

    public GoogleKeepContext(DbContextOptions<GoogleKeepContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tblnote> Tblnotes { get; set; }

    public virtual DbSet<TblnoteWishList> TblnoteWishLists { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//      #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//    => optionsBuilder.UseSqlServer("Server=LAPTOP-MUFM59UB\\SQLEXPRESS;Database=GoogleKeep;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tblnote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Notes");

            entity.ToTable("TBLNOTES");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Color).HasColumnName("COLOR");
            entity.Property(e => e.Createdat).HasColumnName("CREATEDAT");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Isarchive).HasColumnName("ISARCHIVE");
            entity.Property(e => e.Ispinned).HasColumnName("ISPINNED");
            entity.Property(e => e.Istrash).HasColumnName("ISTRASH");
            entity.Property(e => e.Modifiedat).HasColumnName("MODIFIEDAT");
            entity.Property(e => e.Reminder).HasColumnName("REMINDER");
            entity.Property(e => e.Title).HasColumnName("TITLE");
            entity.Property(e => e.Userid).HasColumnName("USERID");
        });

        modelBuilder.Entity<TblnoteWishList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TBLNOTE___3214EC27FC2BB65E");

            entity.ToTable("TBLNOTE_WISH_LIST");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Bookid).HasColumnName("BOOKID");
            entity.Property(e => e.Userid).HasColumnName("USERID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    private DbType GetDbType(object value)
    {
        // Map .NET types to DbType
        if (value is int) return DbType.Int32;
        if (value is string) return DbType.String;
        if (value is DateTime) return DbType.DateTime;
        if (value is decimal) return DbType.Decimal;
        if (value is bool) return DbType.Boolean;
        if (value is long) return DbType.Int64;
        // Add more type mappings as needed
        throw new NotSupportedException($"Type {value.GetType()} is not supported.");
    }

    public async Task<DataSet> ExecuteSPAsync(string storedProcedureName, IDictionary<string, object> parameters = null)
    {

        //var parameters = new Dictionary<string, object>
        //{
        //    { "@Age", age }
        //};

        //return await _context.ExecuteStoredProcedureAsync("GetStudentsByAge", parameters);


        var dataSet = new DataSet();

        // Get the connection from the DbContext
        var connection = (SqlConnection)Database.GetDbConnection();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = storedProcedureName;
            command.CommandType = CommandType.StoredProcedure;

            // Add parameters dynamically
            foreach (var param in parameters)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = param.Key;
                parameter.Value = param.Value ?? DBNull.Value; // Handle null values
                parameter.DbType = GetDbType(param.Value);
                command.Parameters.Add(parameter);
            }

            // Open the connection if it's not already open
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }

            using (var dataAdapter = new SqlDataAdapter((SqlCommand)command))
            {
                // Fill the DataSet
                dataAdapter.Fill(dataSet);
            }
        }

        return dataSet;
    }

    //public async Task<DataSet> ExecuteSpWithoutParamsAsync(string storedProcedureName)
    //{
    //    var dataSet = new DataSet();

    //    try
    //    {
    //        // Get the connection from the DbContext
    //        var connection = (SqlConnection)Database.GetDbConnection();

    //        using (var command = connection.CreateCommand())
    //        {
    //            command.CommandText = storedProcedureName;
    //            command.CommandType = CommandType.StoredProcedure;

    //            // Open the connection if it's not already open
    //            if (connection.State != ConnectionState.Open)
    //            {
    //                await connection.OpenAsync();
    //            }

    //            using (var dataAdapter = new SqlDataAdapter((SqlCommand)command))
    //            {
    //                // Fill the DataSet
    //                dataAdapter.Fill(dataSet);
    //            }
    //        }
    //    }
    //    catch (SqlException ex)
    //    {
    //        // Log SQL exception details
    //        Console.WriteLine($"SQL Error: {ex.Message}");
    //        throw;
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log general exception details
    //        Console.WriteLine($"Error: {ex.Message}");
    //        throw;
    //    }

    //    return dataSet;
    //}


    public async Task<DateTime> GetServerDateAsync()
    {
        DataSet ds = new();

        using var connection = (SqlConnection)Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync();

        using var cmd = connection.CreateCommand();

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "GET_SYSDATE";

        using var adapter = new SqlDataAdapter(cmd);

        adapter.Fill(ds);

        cmd.Parameters.Clear();

        return Convert.ToDateTime(ds.Tables[0].Rows[0]["DATE"]);
    }

    public DataSet GetDataSet(string queryStr, IDataParameter[]? parameters, CommandType commandType, int executionTimeOutInSec = 120)
    {
        DataSet ds = new();

        using var connection = (SqlConnection)Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            connection.Open();

        using var cmd = connection.CreateCommand();

        cmd.CommandType = commandType;
        cmd.CommandText = queryStr;
        cmd.CommandTimeout = executionTimeOutInSec;

        if (parameters != null && parameters.Length > 0)
        {
            foreach (var parameter in parameters)
            {
                cmd.Parameters.Add((SqlParameter)parameter);
            }
        }

        using var adapter = new SqlDataAdapter(cmd);

        adapter.Fill(ds);

        cmd.Parameters.Clear();

        return ds;
    }
    public async Task<DataSet> GetDataSetAsync(string queryStr, IDataParameter[]? parameters, CommandType commandType, int executionTimeOutInSec = 120)
    {
        //IDataParameter[] parameters =
        //{
        //    new SqlParameter("@DepartmentId", 10)
        //};
        //DataSet ds = await dbContext.GetDataSetAsync("SELECT * FROM Employees WHERE DepartmentId = @DepartmentId", parameters,CommandType.Text);
        //DataTable dt = ds.Tables[0].ToList();//ds.Tables[0].FirstOrDefault();

        DataSet ds = new();

        using var connection = (SqlConnection)Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync();

        using var cmd = connection.CreateCommand();

        cmd.CommandType = commandType;
        cmd.CommandText = queryStr;
        cmd.CommandTimeout = executionTimeOutInSec;

        if (parameters != null && parameters.Length > 0)
        {
            foreach (var parameter in parameters)
            {
                cmd.Parameters.Add((SqlParameter)parameter);
            }
        }

        using var adapter = new SqlDataAdapter(cmd);

        adapter.Fill(ds);//NOTE: adapter.Fill(ds) -> is synchronous. So this method is not truly async even though it returns Task<DataSet>.

        cmd.Parameters.Clear();

        return ds;
    }

    public DataTable GetDataTable(string queryStr, SqlParameter[]? parameters, CommandType commandType, int executionTimeOutInSec = 120)
    {
        ////Usage Start
        //SqlParameter[] parameters =
        //{
        //    new SqlParameter("@FirstName", "John"),
        //    new SqlParameter("@Age", 25)
        //};

        //DataTable dt = dbContext.GetDataTable("USP_SEARCH_USERS", parameters, CommandType.StoredProcedure);
        //DataTable dt = dbContext.GetDataTable("SELECT * FROM Users WHERE FirstName = @FirstName and Age = @Age", parameters, CommandType.Text);
        ////Usage End

        DataSet ds = new();

        using var connection = (SqlConnection)Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            connection.Open();

        using var cmd = connection.CreateCommand();

        cmd.CommandType = commandType;
        cmd.CommandText = queryStr;
        cmd.CommandTimeout = executionTimeOutInSec;

        if (parameters != null && parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }

        using var adapter = new SqlDataAdapter(cmd);

        adapter.Fill(ds);

        cmd.Parameters.Clear();

        return ds.Tables[0];

        //insead of DataSet, use DataTable dt = new();
        //using var reader = await cmd.ExecuteReaderAsync();
        //dt.Load(reader);
        //cmd.Parameters.Clear();
        //return dt;
    }

    public async Task<DataTable> GetDataTableAsync(string queryStr, SqlParameter[]? parameters, CommandType commandType, int executionTimeOutInSec = 120)
    {

        ////Usage Start
        //SqlParameter[] parameters =
        //{
        //    new SqlParameter("@FirstName", "John"),
        //    new SqlParameter("@Age", 25)
        //};

        //DataTable dt = await GetDataTableAsync("USP_SEARCH_USERS", parameters, CommandType.StoredProcedure);
        //DataTable dt = await GetDataTableAsync("SELECT * FROM Users WHERE FirstName = @FirstName and Age = @Age", parameters, CommandType.Text);


        //List<UserDto> users = dt.AsEnumerable()
        //    .Select(row => new UserDto
        //    {
        //        UserId = row.Field<int>("UserId"),
        //        UserName = row.Field<string>("UserName")
        //    })
        //    .ToList();
        ////Usage End

        DataSet ds = new();

        using var connection = (SqlConnection)Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync();

        using var cmd = connection.CreateCommand();

        cmd.CommandType = commandType;
        cmd.CommandText = queryStr;
        cmd.CommandTimeout = executionTimeOutInSec;

        if (parameters != null && parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }

        using var adapter = new SqlDataAdapter(cmd);

        adapter.Fill(ds);

        cmd.Parameters.Clear();

        return ds.Tables[0];
    }

}
