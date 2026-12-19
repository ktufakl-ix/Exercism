public class Orm : IDisposable
{
    private Database database;

    public Orm(Database database)
    {
        this.database = database;
    }

    public void Begin()
    {
        try
        {
            if (database.DbState != Database.State.Closed)
            {
                throw new InvalidOperationException();
            }
            else
            {
                database.BeginTransaction();
            }
        }
        catch (InvalidOperationException ex)
        {
            database.Dispose();
        }
    }

    public void Write(string data)
    {
        try
        {
            if (database.DbState != Database.State.TransactionStarted)
            {
                throw new InvalidOperationException();
            }
            else
            {
                database.Write(data);
            }
        }
        catch (InvalidOperationException ex)
        {
            database.Dispose();
        }
    }

    public void Commit()
    {
        try
        {
            if (database.DbState != Database.State.DataWritten)
            {
                throw new InvalidOperationException();
            }
            else
            {
                database.EndTransaction();
            }
        }
        catch (InvalidOperationException ex)
        {
            database.Dispose();
        }
    }

    public void Dispose()
    {
        database.Dispose();
    }
}
