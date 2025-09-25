using ComputerStore.Models.Computers;

namespace ComputerStore.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Computer> InsertComputerAsync(Computer computer);
        IQueryable<Computer> SelectAllComputers();
        ValueTask<Computer> SelectComputerByIdAsync(Guid computerId);
        ValueTask<Computer> UpdateComputerAsync(Computer computer);
        ValueTask<Computer> DeleteComputerAsync(Computer computer);
    }
}
