using BankSystem.EF.Entities;

namespace BankSystem.Services.Services;

public abstract class BaseService : IDisposable
{
    private readonly BankContext context;
    private bool disposed;

    protected BaseService(BankContext context)
    {
        this.context = context;
        this.disposed = false;
    }

    protected BankContext Context
    {
        get
        {
            ObjectDisposedException.ThrowIf(this.disposed, this.GetType().Name);
            return this.context;
        }
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.context?.Dispose();
            }

            this.disposed = true;
        }
    }

    ~BaseService()
    {
        this.Dispose(false);
    }
}

