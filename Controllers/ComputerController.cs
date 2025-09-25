using ComputerStore.Brokers.Storages;
using ComputerStore.Models.Computers;
using ComputerStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Controllers
{
    public class ComputerController : Controller
    {
        private readonly IStorageBroker storageBroker;

        public ComputerController(IStorageBroker storageBroker)
        {
            this.storageBroker = storageBroker;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Post(ComputerViewModel computerViewModel)
        {
            return View(computerViewModel);
        }

        public IActionResult Viewes(ComputerViewModel computerViewModel)
        {
            return View(computerViewModel);
        }

        [HttpPost]
        public async ValueTask<IActionResult> Add(ComputerViewModel computerViewModel)
        {
            Computer computer = new Computer()
            {
                Id = Guid.NewGuid(),
                Name = computerViewModel.Name,
                Brand = computerViewModel.Brand,
                Price = computerViewModel.Price,
                Description = computerViewModel.Description,
            };

            await this.storageBroker.InsertComputerAsync(computer);
            return RedirectToAction("Post");
        }

        [HttpGet]
        public IActionResult GetAllComputers()
        {
            var computers = this.storageBroker.SelectAllComputers();
            return View(computers);
        }

        [HttpPost]
        public async ValueTask<IActionResult> UpdateComputer(ComputerViewModel computerViewModel)
        {
            var computer = await this.storageBroker.SelectComputerByIdAsync(computerViewModel.Id);

            if (computer != null)
            {
                Computer updatedComputer = new Computer()
                {
                    Id = computerViewModel.Id,
                    Name = computerViewModel.Name,
                    Brand = computerViewModel.Brand,
                    Price = computerViewModel.Price,
                    Description = computerViewModel.Description
                };

                await this.storageBroker.UpdateComputerAsync(updatedComputer);
            }

            return RedirectToAction("GetAllComputers");
        }

        [HttpPost]
        public async ValueTask<IActionResult> Delete(ComputerViewModel computerViewModel)
        {
            var deletedComputer =
                await this.storageBroker.SelectComputerByIdAsync(computerViewModel.Id);

            if (deletedComputer != null)
            {
                await this.storageBroker.DeleteComputerAsync(deletedComputer);
            }

            return RedirectToAction("GetAllComputers");
        }
    }
}
