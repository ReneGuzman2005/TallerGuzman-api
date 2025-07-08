using Npgsql;

public interface Idb
{
	NpgsqlConnection db();
}
