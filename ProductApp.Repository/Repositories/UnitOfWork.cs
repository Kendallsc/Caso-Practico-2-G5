using Microsoft.EntityFrameworkCore.Storage;
using ProductApp.Repository.Data;

namespace ProductApp.Repository.Repositories;

/// <summary>
/// Maneja la transacción de base de datos.
/// Como todos los repositorios de una misma petición comparten el MISMO ProductDbContext (Scoped),
/// todo lo que guarden entre BeginTransactionAsync y CommitAsync queda en una sola transacción:
/// o se guarda todo (Commit) o no se guarda nada (Rollback).
/// </summary>
public interface IUnitOfWork
{
    Task BeginTransactionAsync();

    Task CommitAsync();

    Task RollbackAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly ProductDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ProductDbContext context)
    {
        _context = context;
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null) return;
        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackAsync()
    {
        if (_transaction == null) return;
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
