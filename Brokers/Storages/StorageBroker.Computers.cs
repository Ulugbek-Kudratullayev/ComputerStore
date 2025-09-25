using ComputerStore.Models.Computers;
using Microsoft.EntityFrameworkCore;

namespace ComputerStore.Brokers.Storages
{
    public partial class StorageBroker
    {
        DbSet<Computer> Computers { get; set; }

        public async ValueTask<Computer> InsertComputerAsync(Computer computer) =>
            await InsertAsync(computer);

        public IQueryable<Computer> SelectAllComputers() =>
            SelectAll<Computer>();

        public async ValueTask<Computer> SelectComputerByIdAsync(Guid computerId) =>
            await SelectAsync<Computer>(computerId);

        public async ValueTask<Computer> UpdateComputerAsync(Computer computer) =>
            await UpdateAsync(computer);

        public async ValueTask<Computer> DeleteComputerAsync(Computer computer) =>
            await DeleteAsync(computer);
    }
}
