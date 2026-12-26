


using Npgsql;

public class DB
{
    private readonly string db;

    public DB(IConfiguration configuration)
    {
        this.db = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Not found");
    }
    

    public NpgsqlConnection CreateDatabaseConnection()
    {
        return new NpgsqlConnection(db);
    }
}








